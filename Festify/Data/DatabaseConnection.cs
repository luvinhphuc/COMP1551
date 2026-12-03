using DotNetEnv;
using MySqlConnector;

namespace Festify.Data
{
    public sealed class DatabaseConnection
    {
        //resolve the settings on the first database request
        //and reuse the resulting connection string
        private static readonly Lazy<string> ConnectionString = new(BuildConnectionStringCore);

        //each repository operation owns the open
        //connection it receives and disposes it after use
        public MySqlConnection Open()
        {
            var connection = new MySqlConnection(BuildConnectionString());
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                //if opening fails, release the connection here
                //because the caller never receives it
                connection.Dispose();
                throw;
            }
        }

        internal static string BuildConnectionString() => ConnectionString.Value;

        private static string BuildConnectionStringCore()
        {
            //start at the application directory so launching from
            //a different working folder still finds local settings
            string envPath = Path.Combine(AppContext.BaseDirectory, ".env");
            var settings = new Dictionary<string, string>();
            //read local values into a dictionary without
            //changing the environment of the running process
            foreach (var entry in Env.NoEnvVars().TraversePath().Load(envPath))
                //the file reader does not export credentials into
                //the process environment, so the later override
                //check can distinguish the two sources
                settings.TryAdd(entry.Key, entry.Value); //keep the first local value found for each key

            //prefer process settings
            //when local credentials are also present
            string? GetSetting(string key) =>
                Environment.GetEnvironmentVariable(key) ?? settings.GetValueOrDefault(key);

            string? host = GetSetting("DB_HOST");
            string? portText = GetSetting("DB_PORT");
            string? database = GetSetting("DB_DATABASE");
            string? user = GetSetting("DB_USER");
            string? password = GetSetting("DB_PASSWORD");

            //reject missing settings
            //before making a connection attempt
            //an explicitly empty password is
            //distinct from a missing password setting
            bool hasValidPort = uint.TryParse(portText, out uint port) && port is > 0 and <= 65535;
            if (string.IsNullOrWhiteSpace(host) || !hasValidPort ||
                string.IsNullOrWhiteSpace(database) || string.IsNullOrWhiteSpace(user) || password == null)
                throw new InvalidOperationException(
                    "Configure DB_HOST, DB_PORT (1-65535), DB_DATABASE, DB_USER, and DB_PASSWORD in the environment or .env.");

            //let the connector encode the individual settings,
            //including special characters in a password
            return new MySqlConnectionStringBuilder
            {
                Server = host,
                Port = port,
                Database = database,
                UserID = user,
                Password = password,
                //limit both the wait to connect
                //and the default wait for a database command
                ConnectionTimeout = 5, //seconds allowed for the initial connection
                DefaultCommandTimeout = 5, //seconds allowed for a command after connecting
                //prevent the connector from retaining
                //sensitive connection details in
                //the connection string exposed after opening
                PersistSecurityInfo = false
            }.ConnectionString;
        }
    }
}
