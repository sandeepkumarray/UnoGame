using Microsoft.Extensions.DependencyInjection;
using System;
using UnoGame.Core.Models;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.ViewModels
{
    public class ModeSelectViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly NavigationService _nav;

        private int _selectedPlayers;
        private GameVariant _selectedMode;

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

        public RelayCommand SelectModeCommand { get; }
        public RelayCommand BackCommand { get; }

        public ModeSelectViewModel(NavigationService nav)
        {
            _nav = nav;

            SelectModeCommand = new RelayCommand(OnSelectMode);
            BackCommand = new RelayCommand(_ => _nav.GoBack(), _ => _nav.CanGoBack);
        }

        private void OnSelectMode(object? param)
        {
            if (param is string s && System.Enum.TryParse<GameVariant>(s, out var mode))
                SelectedMode = mode;
            else if (param is GameVariant m)
                SelectedMode = m;
            DifficultySelectViewModel _difficultySelectVm = _serviceProvider.GetRequiredService<DifficultySelectViewModel>();
            _difficultySelectVm.SelectedPlayers = SelectedPlayers;
            _difficultySelectVm.SelectedMode = SelectedMode;
            _nav.NavigateOld(_difficultySelectVm);
        }
    }
}