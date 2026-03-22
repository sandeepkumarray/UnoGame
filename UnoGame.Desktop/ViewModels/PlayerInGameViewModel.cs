using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnoGame.Core.Models;
using UnoGame.Desktop.Helpers;

namespace UnoGame.Desktop.ViewModels
{
    public class PlayerInGameViewModel : ViewModelBase
    {
        private readonly Player _model;
        private bool _isActive;

        public string Name => _model.Name;
        public bool IsAI => _model.IsAI;
        public ObservableCollection<Card> Hand { get; } = new();

        public Player PlayerModel => _model;

        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; OnPropertyChanged(); }
        }

        public PlayerInGameViewModel(Player model)
        {
            _model = model;
            RefreshHand();
        }

        public void RefreshHand()
        {
            Hand.Clear();
            foreach (var c in _model.Hand)
                Hand.Add(c);
        }
    }
}
