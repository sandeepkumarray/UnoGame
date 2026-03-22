using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using UnoGame.Core.Models;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Services;
using UnoGame.Desktop.ViewModels.Controls;

namespace UnoGame.Desktop.ViewModels
{
    public class GameTableViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly UnoGameService _game;
        private readonly NavigationService _nav;
        private readonly AnimationService _anim;

        public TopBarViewModel TopBar { get; }

        public ObservableCollection<PlayerInGameViewModel> Players { get; } = new();
        public ObservableCollection<Card> CenterPile { get; } = new();

        private PlayerInGameViewModel? _currentPlayer;
        public PlayerInGameViewModel? CurrentPlayer
        {
            get => _currentPlayer;
            private set { _currentPlayer = value; OnPropertyChanged(); }
        }

        public RelayCommand<Card> PlayCardCommand { get; }
        public RelayCommand DrawCardCommand { get; }
        public RelayCommand CallUnoCommand { get; }
        public RelayCommand PauseCommand { get; }

        public GameTableViewModel(
            UnoGameService game,
            NavigationService nav,
            AnimationService anim,
            TopBarViewModel topBar)
        {
            _game = game;
            _nav = nav;
            _anim = anim;
            TopBar = topBar;

            PlayCardCommand = new RelayCommand<Card>(OnPlayCard, c => CanPlayCard(c));
            DrawCardCommand = new RelayCommand(_ => OnDrawCard(), _ => CanDraw());
            CallUnoCommand = new RelayCommand(_ => OnCallUno(), _ => CanCallUno());
            PauseCommand = new RelayCommand(_ => OnPause());

            _game.PropertyChanged += GameOnPropertyChanged;
            _game.TurnChanged += GameOnTurnChanged;
            _game.GameEnded += GameOnGameEnded;

            Initialize();
        }

        private void Initialize()
        {
            Players.Clear();
            var state = _game.GameState;
            if (state == null) return;

            foreach (var p in state.Players)
                Players.Add(new PlayerInGameViewModel(p));

            RefreshCenterPile();
            UpdateCurrentPlayer();
        }

        private void RefreshCenterPile()
        {
            CenterPile.Clear();
            var state = _game.GameState;
            if (state?.DiscardPile?.Any() == true)
                CenterPile.Add(state.DiscardPile.Last());
        }

        private void UpdateCurrentPlayer()
        {
            var state = _game.GameState;
            if (state == null || state.Players.Count == 0) return;
            var cm = state.Players[state.CurrentPlayerIndex];
            CurrentPlayer = Players.FirstOrDefault(p => p.PlayerModel == cm);
            foreach (var p in Players)
                p.IsActive = (p == CurrentPlayer);
        }

        private void GameOnPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(UnoGameService.GameState))
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    foreach (var p in Players)
                        p.RefreshHand();
                    RefreshCenterPile();
                });
            }
        }

        private void GameOnTurnChanged(object? sender, EventArgs e)
        {
            Application.Current.Dispatcher.Invoke(UpdateCurrentPlayer);
        }

        private void GameOnGameEnded(object? sender, EventArgs e)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                FinishedViewModel _finishedVm = _serviceProvider.GetRequiredService<FinishedViewModel>();
                _finishedVm.LoadFromGame(_game.GameState);
                _nav.NavigateOld(_finishedVm);
            });
        }

        private bool IsPlayersTurn =>
            CurrentPlayer != null &&
            _game.GameState.Players[_game.GameState.CurrentPlayerIndex] == CurrentPlayer.PlayerModel;

        private bool CanPlayCard(Card? card) => card != null && IsPlayersTurn;

        private void OnPlayCard(Card? card)
        {
            if (card == null || !IsPlayersTurn) return;
            _game.PlayCard(CurrentPlayer!.PlayerModel, card, CardColor.Red);
        }

        private bool CanDraw() => IsPlayersTurn && _game.GameState.DiscardPile.Any();

        private void OnDrawCard()
        {
            if (!CanDraw()) return;
            _game.DrawCard(CurrentPlayer!.PlayerModel);
        }

        private bool CanCallUno() => IsPlayersTurn && CurrentPlayer!.Hand.Count == 2;

        private void OnCallUno()
        {
            _game.CallUno(CurrentPlayer!.PlayerModel);
        }

        private void OnPause()
        {
            PauseViewModel _pauseVm = _serviceProvider.GetRequiredService<PauseViewModel> ();
            _pauseVm.AttachToGame(this);
            _nav.NavigateOld(_pauseVm);
        }
    }
}