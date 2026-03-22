using Microsoft.Extensions.DependencyInjection;
using System;
using UnoGame.Desktop.Helpers;

namespace UnoGame.Desktop.Services
{
    public class NavigationService : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Stack<object> _history = new();

        private object? _currentView;
        public object? CurrentView
        {
            get => _currentView;
            private set { _currentView = value; OnPropertyChanged(); }
        }

        public bool CanGoBack => _history.Count > 1;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void NavigateOld(object viewModel)
        {
            if (viewModel == null) return;
            _history.Push(viewModel);
            CurrentView = viewModel;
            OnPropertyChanged(nameof(CanGoBack));
        }

        public void NavigateTo<T>() where T : class
        {
            var viewModel = _serviceProvider.GetRequiredService<T>();
            NavigateOld(viewModel);
        }

        public void GoBack()
        {
            if (_history.Count <= 1) return;
            _history.Pop();
            CurrentView = _history.Peek();
            OnPropertyChanged(nameof(CanGoBack));
        }
    }
}