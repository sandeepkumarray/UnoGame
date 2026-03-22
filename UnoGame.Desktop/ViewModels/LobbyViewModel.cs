using System;
using System.Collections.ObjectModel;
using UnoGame.Core.Models;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.ViewModels
{
    public class LobbyViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly NavigationService _nav;
        private readonly UnoGameService _game;

        private int _selectedPlayers;
        private GameVariant _selectedMode;
        private AIDifficulty _selectedDifficulty;
        private bool _isStarting;

        public int SelectedPlayers
        {
            get => _selectedPlayers;
            set { _selectedPlayers = value; OnPropertyChanged(); OnPropertyChanged(nameof(ModeText)); }
        }

        public GameVariant SelectedMode
        {
            get => _selectedMode;
            set { _selectedMode = value; OnPropertyChanged(); OnPropertyChanged(nameof(ModeText)); }
        }

        public AIDifficulty SelectedDifficulty
        {
            get => _selectedDifficulty;
            set { _selectedDifficulty = value; OnPropertyChanged(); OnPropertyChanged(nameof(ModeText)); }
        }

        public string ModeText => $"{SelectedPlayers} Players • {SelectedMode} • {SelectedDifficulty}";

        public bool IsStarting
        {
            get => _isStarting;
            set { _isStarting = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> PlayerNames { get; } = new();

        public RelayCommand StartGameCommand { get; }
        public RelayCommand BackCommand { get; }

        public LobbyViewModel(
            NavigationService nav,
            UnoGameService game)
        {
            _nav = nav;
            _game = game;

            StartGameCommand = new RelayCommand(_ => StartGame(), _ => !IsStarting);
            BackCommand = new RelayCommand(_ => _nav.GoBack(), _ => _nav.CanGoBack && !IsStarting);
        }

        private async void StartGame()
        {
            IsStarting = true;

            // Populate player names
            PlayerNames.Clear();
            PlayerNames.Add("You");
            for (int i = 1; i < SelectedPlayers; i++)
                PlayerNames.Add($"AI Player {i}");

            // Countdown animation (optional)
            await Task.Delay(1500);

            // Initialize game
            _game.StartGame(SelectedPlayers, SelectedMode, SelectedDifficulty);

            IsStarting = false;
            _nav.NavigateTo<GameTableViewModel>();
        }
    }
}