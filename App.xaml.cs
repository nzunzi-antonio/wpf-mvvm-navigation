using System.Configuration;
using System.Data;
using System.Windows;
using WpfAppNavigation.Stores;
using WpfAppNavigation.ViewModels;
using WpfAppNavigation.ViewsModels;

namespace WpfAppNavigation
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            NavigationStore navigationStore = new NavigationStore();

            navigationStore.CurrentViewModel = new AccountViewModel(navigationStore);

            MainWindow mainWindow = new MainWindow()
            {
                DataContext = new MainViewModel(navigationStore)
            };
            mainWindow.Show();

            base.OnStartup(e);
        }
    }

}
