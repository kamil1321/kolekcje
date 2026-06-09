using CollectionManager.Models;
using CollectionManager.Services;

namespace CollectionManager.Views;

public partial class CollectionPage : ContentPage
{
    readonly CollectionModel collection;

    public CollectionPage(CollectionModel collection)
    {
        InitializeComponent();

        this.collection = collection;

        CollectionName.Text = collection.Name;
        CollectionType.Text = $"Typ: {collection.Type}";

        Refresh();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Refresh();
    }

    void Refresh()
    {
        ItemsView.ItemsSource = null;
        ItemsView.ItemsSource = collection.Items;
    }

    async void AddItemClicked(object sender, EventArgs e)
    {
        string? name = await DisplayPromptAsync("Dodaj element", "Nazwa elementu");

        if (string.IsNullOrWhiteSpace(name))
            return;

        string desc = await DisplayPromptAsync("Dodaj element", "Opis") ?? "";

        collection.Items.Add(new ItemModel
        {
            Name = name.Trim(),
            Description = desc.Trim()
        });

        FileService.Save(MainPage.Collections);

        Refresh();
    }

    async void ItemSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
            return;

        if (e.CurrentSelection[0] is not ItemModel item)
            return;

        ((CollectionView)sender).SelectedItem = null;

        await Navigation.PushAsync(new EditItemPage(collection, item));
    }

    async void DeleteCollectionClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Usuń kolekcję",
            $"Czy na pewno usunąć kolekcję \"{collection.Name}\" wraz ze wszystkimi elementami?",
            "Tak",
            "Nie");

        if (!confirm)
            return;

        MainPage.Collections.Remove(collection);
        FileService.Save(MainPage.Collections);

        await Navigation.PopAsync();
    }

    async void BackToListClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
