using CollectionManager.Views;

namespace CollectionManager
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(
                new MainPage());
        }
    }
}