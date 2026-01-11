using AtelierCroitorie.Maui.Models;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System.Linq;


namespace AtelierCroitorie.Maui.Pages;

public partial class ComenziPage : ContentPage
{
    public ComenziPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var loggedIn = Preferences.Default.Get("is_logged_in", false);
        if (!loggedIn)
        {
            await Shell.Current.GoToAsync("//LoginPage");
            return;
        }

        var comenzi = await App.Database.GetComenziAsync();
        listView.ItemsSource = comenzi;

        if (comenzi.Any(c => c.DataLivrare.Date == DateTime.Today.AddDays(1)))
            await DisplayAlert("Reminder", "Ai o comandă cu livrare mâine!", "OK");
    }

    async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ComandaEditPage
        {
            BindingContext = new ComandaMobile()
        });
    }

    async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is ComandaMobile c)
        {
            await Navigation.PushAsync(new ComandaEditPage
            {
                BindingContext = c
            });
            listView.SelectedItem = null;
        }
    }

    async void OnOpenMapClicked(object sender, EventArgs e)
    {
        var address = "Strada Memorandumului 1, Cluj-Napoca";
        var url = $"https://www.google.com/maps/search/?api=1&query={Uri.EscapeDataString(address)}";
        await Launcher.Default.OpenAsync(url);
    }
 
}
