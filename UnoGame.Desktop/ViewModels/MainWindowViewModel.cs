using System;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly NavigationService _nav;

        public object? CurrentView => _nav.CurrentView;

        public MainWindowViewModel(NavigationService nav)
        {
            _nav = nav;
            _nav.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(NavigationService.CurrentView))
                    OnPropertyChanged(nameof(CurrentView));
            };
            _nav.NavigateTo<MainMenuViewModel>();
        }
    }

}