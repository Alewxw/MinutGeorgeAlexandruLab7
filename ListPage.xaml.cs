using SQLite;
using MinutGeorgeAlexandruLab7.Data;
using MinutGeorgeAlexandruLab7.Models;

namespace MinutGeorgeAlexandruLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    // Primește parametrii transmisi prin GoToAsync
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlert("Date incomplete",
                "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }

        if (slist.Budget <= 0)
        {
            await DisplayAlert("Date invalide",
                "Bugetul trebuie să fie un număr pozitiv.", "OK");
            return;
        }

        slist.Date = DateTime.Now;
        try
        {
            await database.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException)
        {
            // descrierea trebuie să fie unică (atributul [Unique])
            await DisplayAlert("Eroare",
                "Există deja o listă cu această descriere.", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        // o listă nouă, nesalvată (ID = 0), nu există încă în baza de date
        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlert("Confirmare",
                $"Ștergeți lista „{slist.Description}”?", "Da", "Nu");
            if (!confirm)
                return;

            await database.DeleteShopListAsync(slist);
        }
        await Shell.Current.GoToAsync("..");
    }
}
