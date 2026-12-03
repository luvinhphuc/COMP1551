namespace Festify.Models
{
    //the performance fee is a one-time amount
    public sealed class Performer : Person
    {
        public const int MinimumGenreCount = 1;
        public const int MaximumGenreCount = 2;

        private decimal fee;
        private readonly List<Genre> genres = new List<Genre>();

        //the repository and reports can read the genres
        //while all replacements go through validation
        public IReadOnlyList<Genre> Genres => genres.AsReadOnly();

        public void SetGenres(IEnumerable<Genre> values)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));
            //take a copy before checking or clearing the old list
            //this also allows callers to pass
            //the performer's current genre selection
            var replacement = values.ToList();
            //compare saved ids so choosing the same genre
            //twice is caught even through different objects
            if (replacement.Any(g => g == null || g.GenreID <= 0) ||
                replacement.Select(g => g.GenreID).Distinct().Count() != replacement.Count)
            {
                throw new ArgumentException("Select different saved genres.");
            }
            //replace the whole selection only
            //after every link has passed validation
            //the service checks the required number
            //of genres when the booking is saved
            genres.Clear();
            genres.AddRange(replacement);
        }

        public Performer(string fullName, string phoneNumber, string email, decimal fee, int personID = 0)
            : base(fullName, phoneNumber, email, personID)
        {
            Fee = fee;
        }

        public override string Role => "Performer";

        //both new bookings and later fee
        //changes use the same monetary precision
        public decimal Fee
        {
            get => fee;
            set => fee = ModelValidation.Money(value, nameof(Fee));
        }
    }
}
