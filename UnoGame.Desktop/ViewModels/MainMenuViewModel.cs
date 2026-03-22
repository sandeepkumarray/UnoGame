using System;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Services;
using UnoGame.Desktop.ViewModels.Controls;

namespace UnoGame.Desktop.ViewModels
{
    public class MainMenuViewModel : ViewModelBase
    {
        private readonly NavigationService _nav;

        public TopBarViewModel TopBar { get; }

        public RelayCommand PlayCommand { get; }
        public RelayCommand SettingsCommand { get; }
        public RelayCommand MultiplayerCommand { get; }
        public RelayCommand HowToPlayCommand { get; }

        public MainMenuViewModel(
            NavigationService nav,
            TopBarViewModel topBar)
        {
            _nav = nav;
            TopBar = topBar;

            PlayCommand = new RelayCommand(_ => _nav.NavigateTo<PlayerSelectViewModel>());
            SettingsCommand = new RelayCommand(_ => _nav.NavigateTo<PlayerSelectViewModel>());
            MultiplayerCommand = new RelayCommand(_ => _nav.NavigateTo<PlayerSelectViewModel>());
            HowToPlayCommand = new RelayCommand(_ => _nav.NavigateTo<PlayerSelectViewModel>());
        }
    }
}