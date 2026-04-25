using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfAppNavigation.Commands;
using WpfAppNavigation.Services;
using WpfAppNavigation.Stores;

namespace WpfAppNavigation.ViewsModels
{
    public class HomeViewModel: ViewModelBase
    {
        public String WelcomeText => "Bem-vindo à Home! Esta é a página inicial do aplicativo.";

        public ICommand NavigateLoginCommand { get; }

        public HomeViewModel(NavigationStore navigationStore) {
            NavigateLoginCommand = new NavigateCommand<LoginViewModel>(new NavigationService<LoginViewModel>(navigationStore, () => new LoginViewModel(navigationStore)));
        }  
    }
}
