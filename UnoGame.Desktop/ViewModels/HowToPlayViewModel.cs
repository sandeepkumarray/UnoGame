using System;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.ViewModels
{
    public class HowToPlayViewModel : ViewModelBase
    {
        private readonly NavigationService _nav;

        public RelayCommand BackCommand { get; }

        public HowToPlayViewModel(NavigationService nav)
        {
            _nav = nav;
            BackCommand = new RelayCommand(_ => _nav.GoBack(), _ => _nav.CanGoBack);
        }
    }
}