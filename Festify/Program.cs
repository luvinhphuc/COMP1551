namespace Festify
{
    internal static class Program
    {
        //the windows clipboard needs the main ui
        //thread in a single-threaded apartment
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            //the form owns the message loop and the controller
            //connects its events to festival operations
            using var mainForm = new Views.MainForm();
            using var controller = new Controllers.MainController(mainForm);
            //both stay alive until the main window closes
            //so their event handlers can be released together
            Application.Run(mainForm);
        }
    }
}
