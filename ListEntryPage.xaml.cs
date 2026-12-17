using MinutGeorgeAlexandruLab7.Data;
using MinutGeorgeAlexandruLab7.Models;

namespace MinutGeorgeAlexandruLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlert("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }
        try
        {
            collectionView.ItemsSource = await service.GetShopListsAsync();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlert("Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(e.NewTextValue))
                collectionView.ItemsSource = await service.GetShopListsAsync();
            else
                collectionView.ItemsSource = await service.SearchShopListsAsync(e.NewTextValue);
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlert("Eroare",
                $"Căutarea nu a putut fi efectuată: {ex.Message}", "OK");
        }
    }

    async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            collectionView.ItemsSource = await service.GetShopListsAsync();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlert("Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
        refreshView.IsRefreshing = false;
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}
