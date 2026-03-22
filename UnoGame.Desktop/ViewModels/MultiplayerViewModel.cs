using System;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.ViewModels
{
    public class MultiplayerViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly NavigationService _nav;

        public RelayCommand HostGameCommand { get; }
        public RelayCommand JoinGameCommand { get; }
        public RelayCommand BackCommand { get; }

        public MultiplayerViewModel(NavigationService nav)
        {
            _nav = nav;

            HostGameCommand = new RelayCommand(_ => HostGame());
            JoinGameCommand = new RelayCommand(_ => JoinGame());
            BackCommand = new RelayCommand(_ => _nav.GoBack(), _ => _nav.CanGoBack);
        }

        private void HostGame()
        {
            // TODO: Implement multiplayer hosting
        }

        private void JoinGame()
        {
            // TODO: Implement multiplayer joining
        }
    }
}