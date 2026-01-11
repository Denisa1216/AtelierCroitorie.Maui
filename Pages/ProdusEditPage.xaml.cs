using AtelierCroitorie.Maui.Models;
namespace AtelierCroitorie.Maui.Pages;

public partial class ProdusEditPage : ContentPage
{
	public ProdusEditPage()
	{
		InitializeComponent();
	}
    async void OnSaveClicked(object sender, EventArgs e)
    {
        var p = (ProdusMobile)BindingContext;

        if (string.IsNullOrWhiteSpace(p.Tip))
        {
            await DisplayAlert("Eroare", "Tipul produsului este obligatoriu.", "OK");
            return;
        }

        await App.Database.SaveProdusAsync(p);
        await Navigation.PopAsync();
    }

    async void OnDeleteClicked(object sender, EventArgs e)
    {
        var p = (ProdusMobile)BindingContext;

        if (p.ID == 0)
        {
            await Navigation.PopAsync();
            return;
        }

        await App.Database.DeleteProdusAsync(p);
        await Navigation.PopAsync();
    }
}