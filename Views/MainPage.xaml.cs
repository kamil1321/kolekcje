
using CollectionManager.Models;
using CollectionManager.Services;
using System.Diagnostics;

namespace CollectionManager.Views;

public partial class MainPage : ContentPage
{
    public static List<CollectionModel> Collections { get; private set; } = new();

    public MainPage()
    {
        InitializeComponent();

        Collections = FileService.Load();


#if DEBUG
        Debug.WriteLine("Ścieżka pliku:");
        Debug.WriteLine(FileService.GetPath());
#endif

        RefreshList();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshList();
    }

    void RefreshList()
    {
        CollectionList.ItemsSource = null;
        CollectionList.ItemsSource = Collections;
    }

    async void AddCollectionClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddCollectionPage());
    }

    async void CollectionSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
            return;

        if (e.CurrentSelection[0] is not CollectionModel collection)
            return;

        ((CollectionView)sender).SelectedItem = null;

        await Navigation.PushAsync(new CollectionPage(collection));
    }
}
