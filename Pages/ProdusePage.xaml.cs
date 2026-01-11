using AtelierCroitorie.Maui.Models;
namespace AtelierCroitorie.Maui.Pages;

public partial class ProdusePage : ContentPage
{
    private readonly int _comandaId;

    public ProdusePage(int comandaId)
    {
        InitializeComponent();
        _comandaId = comandaId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listView.ItemsSource = await App.Database.GetProduseByComandaAsync(_comandaId);
    }

    async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProdusEditPage
        {
            BindingContext = new ProdusMobile { ComandaID = _comandaId }
        });
    }

    async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is ProdusMobile p)
        {
            await Navigation.PushAsync(new ProdusEditPage { BindingContext = p });
            listView.SelectedItem = null;
        }
    }
}