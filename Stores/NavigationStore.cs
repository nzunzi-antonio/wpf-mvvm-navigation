using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfAppNavigation.ViewsModels;

namespace WpfAppNavigation.Stores
{
    public class NavigationStore
    {
        public event Action CurrentViewModelChanged;

        private ViewModelBase _currentViewModel;

        public ViewModelBase CurrentViewModel {
            get => _currentViewModel;

            set
            {
                _currentViewModel = value;
                OnChangeCurrentViewModelChanged();
            }
        }

        private void OnChangeCurrentViewModelChanged()
        {
            CurrentViewModelChanged?.Invoke();
        }
    }
}
