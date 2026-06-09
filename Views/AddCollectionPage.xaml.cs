using CollectionManager.Models;
using CollectionManager.Services;

namespace CollectionManager.Views;

public partial class AddCollectionPage : ContentPage
{
    public AddCollectionPage()
    {
        InitializeComponent();
    }

    async void SaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlert("Błąd", "Podaj nazwę kolekcji.", "OK");
            return;
        }

        MainPage.Collections.Add(new CollectionModel
        {
            Name = NameEntry.Text.Trim(),
            Type = TypeEntry.Text?.Trim() ?? ""
        });

        FileService.Save(MainPage.Collections);

        await Navigation.PopAsync();
    }
}
