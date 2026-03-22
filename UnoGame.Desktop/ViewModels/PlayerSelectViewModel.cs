using Microsoft.Extensions.DependencyInjection;
using System;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.ViewModels
{
    public class PlayerSelectViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly NavigationService _nav;

        private int _selectedPlayers;
        public int SelectedPlayers
        {
            get => _selectedPlayers;
            set { _selectedPlayers = value; OnPropertyChanged(); }
        }

        public RelayCommand SelectPlayersCommand { get; }
        public RelayCommand BackCommand { get; }

        public PlayerSelectViewModel(NavigationService nav)
        {
            _nav = nav;

            SelectPlayersCommand = new RelayCommand(OnSelectPlayers);
            BackCommand = new RelayCommand(_ => _nav.GoBack(), _ => _nav.CanGoBack);
        }

        private void OnSelectPlayers(object? param)
        {
            if (param is string s && int.TryParse(s, out var n))
                SelectedPlayers = n;
            else if (param is int i)
                SelectedPlayers = i;
            ModeSelectViewModel _modeSelectVm = _serviceProvider.GetRequiredService<ModeSelectViewModel>();
            _modeSelectVm.SelectedPlayers = SelectedPlayers;
            _nav.NavigateOld(_modeSelectVm);
        }
    }
}