using CollectionManager.Models;
using CollectionManager.Services;

namespace CollectionManager.Views;

public partial class EditItemPage : ContentPage
{
    readonly CollectionModel collection;
    readonly ItemModel item;

    public EditItemPage(CollectionModel collection, ItemModel item)
    {
        InitializeComponent();

        this.collection = collection;
        this.item = item;

        NameEntry.Text = item.Name;
        DescriptionEntry.Text = item.Description;
    }

    async void SaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlert("Błąd", "Podaj nazwę elementu.", "OK");
            return;
        }

        item.Name = NameEntry.Text.Trim();
        item.Description = DescriptionEntry.Text?.Trim() ?? "";

        FileService.Save(MainPage.Collections);

        await Navigation.PopAsync();
    }

    async void DeleteClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Usuń element",
            $"Czy na pewno usunąć \"{item.Name}\"?",
            "Tak",
            "Nie");

        if (!confirm)
            return;

        collection.Items.Remove(item);

        FileService.Save(MainPage.Collections);

        await Navigation.PopAsync();
    }
}
