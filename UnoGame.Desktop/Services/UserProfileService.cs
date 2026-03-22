using System;
using UnoGame.Desktop.Data.Repositories;
using UnoGame.Desktop.Model;

namespace UnoGame.Desktop.Services
{
    public class UserProfileService
    {
        private readonly UserRepository _userRepo;
        private UserProfile? _current;

        public UserProfile Current => _current!;

        public UserProfileService(UserRepository userRepo)
        {
            _userRepo = userRepo;
            LoadOrCreateDefault();
        }

        private void LoadOrCreateDefault()
        {
            _current = _userRepo.GetByUsername("Player1");
            if (_current == null)
            {
                _current = new UserProfile
                {
                    Username = "Player1",
                    Level = 1,
                    Experience = 0,
                    GamesPlayed = 0,
                    GamesWon = 0
                };
                _userRepo.Insert(_current);
                _current = _userRepo.GetByUsername("Player1");
            }
        }

        public void AddExperience(int xp)
        {
            _current!.Experience += xp;
            while (_current.Experience >= _current.ExperienceToNextLevel)
            {
                _current.Experience -= _current.ExperienceToNextLevel;
                _current.Level++;
            }
            _userRepo.Update(_current);
        }
    }
}