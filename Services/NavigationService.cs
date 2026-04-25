using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfAppNavigation.Stores;
using WpfAppNavigation.ViewsModels;

namespace WpfAppNavigation.Services
{
    public class NavigationService<TViewMode> 
        where TViewMode : ViewModelBase
    {
        private readonly NavigationStore _navigationStore;
        private readonly Func<TViewMode> _createViewModel;

        public NavigationService(NavigationStore navigationStore, Func<TViewMode> createViewModel)
        {
            _navigationStore = navigationStore;
            _createViewModel = createViewModel;
        }


        public void Navigate()
        {
            _navigationStore.CurrentViewModel = _createViewModel();
        }
    }
}
