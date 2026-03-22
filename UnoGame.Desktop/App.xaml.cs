using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using UnoGame.Desktop.Services;
using UnoGame.Desktop.ViewModels;
using UnoGame.Desktop.ViewModels.Controls;
using UnoGame.Desktop.Views;
using UnoGame.Core.Engine;
using UnoGame.Core.AI;
using UnoGame.Desktop.Data.Repositories;
using UnoGame.Core.Factory;

namespace UnoGame.Desktop
{
    public partial class App : Application
    {
        public IServiceProvider Services { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var sc = new ServiceCollection();

            // Core engine
            sc.AddSingleton<ICardFactory, UnoGame.Core.Factory.CardFactory>();
            sc.AddSingleton<IGameRuleValidator, UnoGame.Core.Engine.GameRuleValidator>();
            sc.AddSingleton<UnoGameEngine>();
            sc.AddSingleton<IAIPlayer, AIPlayerEngine>();

            // Infrastructure
            sc.AddSingleton<DatabaseService>();
            sc.AddSingleton<UserRepository>();
            sc.AddSingleton<GameSettingsRepository>();
            sc.AddSingleton<GameHistoryRepository>();

            sc.AddSingleton<UnoGameService>();
            sc.AddSingleton<NavigationService>();
            sc.AddSingleton<DialogService>();
            sc.AddSingleton<AnimationService>();
            sc.AddSingleton<UserProfileService>();

            // ViewModels
            sc.AddSingleton<MainWindowViewModel>();
            sc.AddSingleton<MainMenuViewModel>();
            sc.AddSingleton<PlayerSelectViewModel>();
            sc.AddSingleton<ModeSelectViewModel>();
            sc.AddSingleton<DifficultySelectViewModel>();
            sc.AddSingleton<LobbyViewModel>();
            sc.AddSingleton<GameTableViewModel>();
            sc.AddSingleton<PauseViewModel>();
            sc.AddSingleton<FinishedViewModel>();
            sc.AddSingleton<SettingsViewModel>();
            sc.AddSingleton<MultiplayerViewModel>();
            sc.AddSingleton<HowToPlayViewModel>();
            sc.AddSingleton<TopBarViewModel>();

            // Views
            sc.AddSingleton<MainWindow>();

            Services = sc.BuildServiceProvider();

            var mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.DataContext = Services.GetRequiredService<MainWindowViewModel>();
            mainWindow.Show();
        }
    }
}
