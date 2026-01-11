using AtelierCroitorie.Maui.Data;
using System.IO;

namespace AtelierCroitorie.Maui
{
    public partial class App : Application
    {
        static AtelierDatabase? database;

        public static AtelierDatabase Database =>
            database ??= new AtelierDatabase(
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AtelierCroitorie.db3"));
        public App()
        {
            InitializeComponent();

            InitializeComponent();
            MainPage = new AppShell();

            
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                var loggedIn = Preferences.Default.Get("is_logged_in", false);
                if (loggedIn)
                    await Shell.Current.GoToAsync("//ComenziPage");
                else
                    await Shell.Current.GoToAsync("//LoginPage");
            });
        }
    }
}


