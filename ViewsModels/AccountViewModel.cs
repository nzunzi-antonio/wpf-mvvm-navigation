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
    class AccountViewModel : ViewModelBase
    {
        public String WelcomeText => "Bem-vindo à Account! Esta é a página de contas do aplicativo.";

        public ICommand NavigateHomeCommand { get; }

        public AccountViewModel(NavigationStore navigationStore) {

            NavigateHomeCommand = new NavigateCommand<HomeViewModel>(navigationStore, () => new HomeViewModel(navigationStore));

        }
    }
}
