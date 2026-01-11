using AtelierCroitorie.Maui.Models;
namespace AtelierCroitorie.Maui.Pages;


public partial class ComandaEditPage : ContentPage
{
	public ComandaEditPage()
	{
		InitializeComponent();
	}
    async void OnSaveClicked(object sender, EventArgs e)
    {
        var c = (ComandaMobile)BindingContext;

        if (string.IsNullOrWhiteSpace(c.ClientEmail) || !c.ClientEmail.Contains("@"))
        {
            await DisplayAlert("Eroare", "Introdu un email valid.", "OK");
            return;
        }
        if (string.IsNullOrWhiteSpace(c.Descriere))
        {
            await DisplayAlert("Eroare", "Descrierea este obligatorie.", "OK");
            return;
        }

        await App.Database.SaveComandaAsync(c);
        await Navigation.PopAsync();
    }

    async void OnDeleteClicked(object sender, EventArgs e)
    {
        var c = (ComandaMobile)BindingContext;
        if (c.ID == 0)
        {
            await Navigation.PopAsync();
            return;
        }

        await App.Database.DeleteComandaAsync(c);
        await Navigation.PopAsync();
    }

    async void OnProduseClicked(object sender, EventArgs e)
    {
        var c = (ComandaMobile)BindingContext;
        if (c.ID == 0)
        {
            await DisplayAlert("Info", "Salvează comanda înainte să adaugi produse.", "OK");
            return;
        }

        await Navigation.PushAsync(new ProdusePage(c.ID));
    }
}