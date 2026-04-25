using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfAppNavigation.Commands;
using WpfAppNavigation.Models;
using WpfAppNavigation.Services;
using WpfAppNavigation.Stores;

namespace WpfAppNavigation.ViewsModels
{
    public class AccountViewModel : ViewModelBase
    {
        private readonly Account _account;

        public string Username => _account.Username;
        public string Email => _account.Email;


        public ICommand NavigateHomeCommand { get; }

        public AccountViewModel(Account account, NavigationStore navigationStore) {

            _account = account;

            NavigateHomeCommand = new NavigateCommand<HomeViewModel>(new NavigationService<HomeViewModel>(navigationStore, () => new HomeViewModel(navigationStore)));
        }
    }
}
