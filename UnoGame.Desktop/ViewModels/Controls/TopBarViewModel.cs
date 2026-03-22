using System;
using UnoGame.Desktop.Helpers;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.ViewModels.Controls
{
    public class TopBarViewModel : ViewModelBase
    {
        private readonly UserProfileService _userService;

        public string Username => _userService.Current.Username;
        public string LevelText => $"Level {_userService.Current.Level}";
        public string ExperienceText => $"{_userService.Current.Experience} / {_userService.Current.ExperienceToNextLevel} XP";
        public double ExperienceProgress =>
            (double)_userService.Current.Experience / _userService.Current.ExperienceToNextLevel;

        public TopBarViewModel(UserProfileService userService)
        {
            _userService = userService;
        }
    }
}