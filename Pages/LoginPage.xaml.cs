using AtelierCroitorie.Maui.Models;
using Microsoft.Maui.Storage;
namespace AtelierCroitorie.Maui.Pages;

public partial class LoginPage : ContentPage
{
    
    private const string DemoEmail = "client@test.com";
    private const string DemoPassword = "1234";

    public LoginPage()
    {
        InitializeComponent();
    }

    async void OnLoginClicked(object sender, EventArgs e)
    {
        var email = EmailEntry.Text?.Trim() ?? "";
        var pass = PasswordEntry.Text ?? "";

        ErrorLabel.IsVisible = false;

      
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
        {
            ShowError("Introdu un email valid.");
            return;
        }
        if (string.IsNullOrWhiteSpace(pass))
        {
            ShowError("Parola este obligatorie.");
            return;
        }


        if (email.Equals(DemoEmail, StringComparison.OrdinalIgnoreCase) && pass == DemoPassword)
        {
            Preferences.Default.Set("is_logged_in", true);
            Preferences.Default.Set("user_email", email);

            
            await Shell.Current.GoToAsync("//ComenziPage");
            return;
        }

        ShowError("Email sau parolă incorecte.");
    }

    private void ShowError(string msg)
    {
        ErrorLabel.Text = msg;
        ErrorLabel.IsVisible = true;
    }
}