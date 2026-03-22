using Microsoft.Extensions.DependencyInjection;
using System;
using UnoGame.Core.Models;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.ViewModels
{
    public class DifficultySelectViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly NavigationService _nav;

        private int _selectedPlayers;
        private GameVariant _selectedMode;
        private AIDifficulty _selectedDifficulty;

        public int SelectedPlayers
        {
            get => _selectedPlayers;
            set { _selectedPlayers = value; OnPropertyChanged(); }
        }

        public GameVariant SelectedMode
        {
            get => _selectedMode;
            set { _selectedMode = value; OnPropertyChanged(); }
        }

        public AIDifficulty SelectedDifficulty
        {
            get => _selectedDifficulty;
            set { _selectedDifficulty = value; OnPropertyChanged(); }
        }

        public RelayCommand SelectDifficultyCommand { get; }
        public RelayCommand BackCommand { get; }

        public DifficultySelectViewModel(NavigationService nav)
        {
            _nav = nav;

            SelectDifficultyCommand = new RelayCommand(OnSelectDifficulty);
            BackCommand = new RelayCommand(_ => _nav.GoBack(), _ => _nav.CanGoBack);
        }

        private void OnSelectDifficulty(object? param)
        {
            if (param is string s && System.Enum.TryParse<AIDifficulty>(s, out var diff))
                SelectedDifficulty = diff;
            else if (param is AIDifficulty d)
                SelectedDifficulty = d;

            var _lobbyVm = _serviceProvider.GetRequiredService<LobbyViewModel>();
            _lobbyVm.SelectedPlayers = SelectedPlayers;
            _lobbyVm.SelectedMode = SelectedMode;
            _lobbyVm.SelectedDifficulty = SelectedDifficulty;
            _nav.NavigateOld(_lobbyVm);
        }
    }
}