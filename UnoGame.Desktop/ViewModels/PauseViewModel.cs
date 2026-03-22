using System;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.ViewModels
{
    public class PauseViewModel : ViewModelBase
    {
        private readonly NavigationService _nav;
        private GameTableViewModel? _gameTableVm;

        public RelayCommand ResumeCommand { get; }
        public RelayCommand QuitCommand { get; }

        public PauseViewModel(NavigationService nav)
        {
            _nav = nav;

            ResumeCommand = new RelayCommand(_ => Resume());
            QuitCommand = new RelayCommand(_ => Quit());
        }

        public void AttachToGame(GameTableViewModel gameTableVm)
        {
            _gameTableVm = gameTableVm;
        }

        private void Resume()
        {
            if (_gameTableVm != null)
                _nav.NavigateOld(_gameTableVm);
        }

        private void Quit()
        {
            _nav.NavigateTo<MainMenuViewModel>();
        }
    }
}