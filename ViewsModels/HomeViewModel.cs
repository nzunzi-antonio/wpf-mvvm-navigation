using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfAppNavigation.Commands;
using WpfAppNavigation.Stores;

namespace WpfAppNavigation.ViewsModels
{
    class HomeViewModel: ViewModelBase
    {
        public String WelcomeText => "Bem-vindo à Home! Esta é a página inicial do aplicativo.";

        public ICommand NavigateAccountCommand { get; }

        public HomeViewModel(NavigationStore navigationStore) {
            NavigateAccountCommand = new NavigateCommand<AccountViewModel>(navigationStore, () => new AccountViewModel(navigationStore));
        }  
    }
}
