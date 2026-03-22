using System;
using UnoGame.Desktop.Data.Repositories;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Model;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.ViewModels
{
    public class SettingsViewModel : ViewModelBase
    {
        private readonly NavigationService _nav;
        private readonly GameSettingsRepository _settingsRepo;
        private GameSettings _settings;

        public bool SoundEnabled
        {
            get => _settings.SoundEnabled;
            set { _settings.SoundEnabled = value; OnPropertyChanged(); }
        }

        public double MusicVolume
        {
            get => _settings.MusicVolume;
            set { _settings.MusicVolume = value; OnPropertyChanged(); }
        }

        public double SfxVolume
        {
            get => _settings.SfxVolume;
            set { _settings.SfxVolume = value; OnPropertyChanged(); }
        }

        public string Theme
        {
            get => _settings.Theme;
            set { _settings.Theme = value; OnPropertyChanged(); }
        }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public SettingsViewModel(NavigationService nav, GameSettingsRepository settingsRepo)
        {
            _nav = nav;
            _settingsRepo = settingsRepo;
            _settings = _settingsRepo.Get() ?? new GameSettings();

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _nav.GoBack(), _ => _nav.CanGoBack);
        }

        private void Save()
        {
            _settingsRepo.Update(_settings);
            _nav.GoBack();
        }
    }
}