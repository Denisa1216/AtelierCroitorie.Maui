using Microsoft.Maui.Storage;
namespace AtelierCroitorie.Maui.Pages;

public partial class AboutPage : ContentPage
{
	public AboutPage()
	{
		InitializeComponent();
	}
    async void OnLogoutClicked(object sender, EventArgs e)
    {
        Preferences.Default.Set("is_logged_in", false);
        Preferences.Default.Remove("user_email");

        await Shell.Current.GoToAsync("//LoginPage");
    }
}