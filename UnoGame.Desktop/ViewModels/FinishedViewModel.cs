using System;
using System.Collections.ObjectModel;
using UnoGame.Core.Models;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.ViewModels
{
    public class FinishedViewModel : ViewModelBase
    {
        private readonly NavigationService _nav;

        private string _winnerName = "";
        public string WinnerName
        {
            get => _winnerName;
            set { _winnerName = value; OnPropertyChanged(); }
        }

        public ObservableCollection<PlayerScore> Scores { get; } = new();

        public RelayCommand PlayAgainCommand { get; }
        public RelayCommand MainMenuCommand { get; }

        public FinishedViewModel(NavigationService nav)
        {
            _nav = nav;

            PlayAgainCommand = new RelayCommand(_ => PlayAgain());
            MainMenuCommand = new RelayCommand(_ => _nav.NavigateTo<MainMenuViewModel>());
        }

        public void LoadFromGame(GameState state)
        {
            Scores.Clear();
            if (state?.Players == null) return;

            // Assume winner is first player with 0 cards (simplified)
            var winner = state.Players.FirstOrDefault(p => p.Hand.Count == 0);
            WinnerName = winner?.Name ?? "Unknown";

            foreach (var p in state.Players)
            {
                Scores.Add(new PlayerScore
                {
                    Name = p.Name,
                    CardsLeft = p.Hand.Count,
                    IsWinner = p == winner
                });
            }
        }

        private void PlayAgain()
        {
            _nav.NavigateTo<LobbyViewModel>();
        }

        public class PlayerScore
        {
            public string Name { get; set; } = "";
            public int CardsLeft { get; set; }
            public bool IsWinner { get; set; }
        }
    }
}