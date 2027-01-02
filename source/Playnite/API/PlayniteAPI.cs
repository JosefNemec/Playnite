using Newtonsoft.Json;
using Playnite.SDK;
using Playnite.SDK.Models;
using Playnite.SDK.Plugins;
using Playnite.Settings;
using Playnite.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Playnite.Plugins;
using System.Threading;
using Playnite.Database;
using Playnite.Input;
using Playnite.SDK.Events;
using static Microsoft.Scripting.Hosting.Shell.ConsoleHostOptions;

namespace Playnite.API
{
    public interface IPlayniteAPIRoot
    {
        string ExpandGameVariables(Game game, string inputString);
        GameAction ExpandGameVariables(Game game, GameAction action);
        string ExpandGameVariables(Game game, string inputString, string emulatorDir);
        void StartGame(Guid gameId);
        void InstallGame(Guid gameId);
        void UninstallGame(Guid gameId);
        void AddCustomElementSupport(Plugin source, AddCustomElementSupportArgs args);
        void AddSettingsSupport(Plugin source, AddSettingsSupportArgs args);
        void AddConvertersSupport(Plugin source, AddConvertersSupportArgs args);
        List<GamepadController> GetConnectedControllers();
        IReadOnlyList<IGamepad> GetConnectedControllers2();
        void StartGameAction(Guid gameId, GameAction action);
        void ShutdownPlaynite();
        void RestartPlaynite();
        void RestartPlayniteInSafeMode();
        void SwitchMode();
        void ShutdownSystem();
        void HibernateSystem();
        void SleepSystem();
        void RestartSystem();
        void LockSystem();
        void LogoutUser();
    }

    public class PlayniteApiRoot : IPlayniteAPIRoot
    {
        private static readonly ILogger logger = LogManager.GetLogger();
        private readonly GamesEditor gameEditor;
        private readonly ExtensionFactory extensions;
        private readonly GameDatabase database;
        private readonly ViewModels.MainViewModelBase mainModel;
        private readonly SynchronizationContext execContext;

        public PlayniteApiRoot(
            GamesEditor gameEditor,
            ExtensionFactory extensions,
            GameDatabase database,
            ViewModels.MainViewModelBase mainModel)
        {
            this.gameEditor = gameEditor;
            this.extensions = extensions;
            this.database = database;
            this.mainModel = mainModel;
            execContext = SynchronizationContext.Current;
        }

        public string ExpandGameVariables(Game game, string inputString)
        {
            return game?.ExpandVariables(inputString);
        }

        public string ExpandGameVariables(Game game, string inputString, string emulatorDir)
        {
            return game?.ExpandVariables(inputString, emulatorDir: emulatorDir);
        }

        public GameAction ExpandGameVariables(Game game, GameAction action)
        {
            return action?.ExpandVariables(game);
        }

        public void StartGame(Guid gameId)
        {
            var game = database.Games.Get(gameId);
            if (game == null)
            {
                logger.Error($"Can't start game, game ID {gameId} not found.");
            }
            else
            {
                // Run on main thread for edge cases like this:
                // https://www.reddit.com/r/playnite/comments/slyg99/boot_another_game_as_a_play_action/
                execContext.Send((_) => gameEditor.PlayGame(game, false), null);
            }
        }

        public void InstallGame(Guid gameId)
        {
            var game = database.Games.Get(gameId);
            if (game == null)
            {
                logger.Error($"Can't install game, game ID {gameId} not found.");
            }
            else
            {
                gameEditor.InstallGame(game);
            }
        }

        public void UninstallGame(Guid gameId)
        {
            var game = database.Games.Get(gameId);
            if (game == null)
            {
                logger.Error($"Can't uninstall game, game ID {gameId} not found.");
            }
            else
            {
                gameEditor.UnInstallGame(game);
            }
        }

        public void AddCustomElementSupport(Plugin source, AddCustomElementSupportArgs args)
        {
            extensions.AddCustomElementSupport(source, args);
        }

        public void AddSettingsSupport(Plugin source, AddSettingsSupportArgs args)
        {
            extensions.AddSettingsSupport(source, args);
        }

        public void AddConvertersSupport(Plugin source, AddConvertersSupportArgs args)
        {
            extensions.AddConvertersSupport(source, args);
        }

        public List<GamepadController> GetConnectedControllers()
        {
            return mainModel.App.GameController.Controllers.Cast<GamepadController>().ToList();
        }

        public IReadOnlyList<IGamepad> GetConnectedControllers2()
        {
            return mainModel.App.GameController.Controllers;
        }

        public void StartGameAction(Guid gameId, GameAction action)
        {
            var game = mainModel.Database.Games.Get(gameId);
            if (game is null)
                return;

            mainModel.App.GamesEditor.ActivateAction(game, action);
        }

        public void ShutdownPlaynite()
        {
            mainModel.ShutdownApp();
        }

        public void RestartPlaynite()
        {
            mainModel.RestartAppSkipLibUpdate();
        }

        public void RestartPlayniteInSafeMode()
        {
            mainModel.RestartAppSafe();
        }

        public void SwitchMode()
        {
            mainModel.SwitchMode();
        }

        public void ShutdownSystem()
        {
            mainModel.App.QuitAndExecute(Computer.Shutdown, AppShutdownMode.Shutdown);
        }

        public void HibernateSystem()
        {
            try
            {
                Computer.Hibernate();
            }
            catch (Exception e)
            {
                Dialogs.ShowErrorMessage(e.Message, "");
            }
        }

        public void SleepSystem()
        {
            try
            {
                Computer.Sleep();
            }
            catch (Exception e)
            {
                Dialogs.ShowErrorMessage(e.Message, "");
            }
        }

        public void RestartSystem()
        {
            mainModel.App.QuitAndStart(AppShutdownMode.Shutdown, Computer.RestartCmd.path, Computer.RestartCmd.args);
        }

        public void LockSystem()
        {
            try
            {
                Computer.Lock();
            }
            catch (Exception e)
            {
                Dialogs.ShowErrorMessage(e.Message, "");
            }
        }

        public void LogoutUser()
        {
            try
            {
                Computer.Logout();
                ShutdownPlaynite();
            }
            catch (Exception e)
            {
                Dialogs.ShowErrorMessage(e.Message, "");
            }
        }
    }

    public class PlayniteAPI : IPlayniteAPI
    {
        public IPlayniteAPIRoot RootApi { get; set; }
        public IDialogsFactory Dialogs { get; set; }
        public IGameDatabaseAPI Database { get; set; }
        public IMainViewAPI MainView { get; set; }
        public IPlaynitePathsAPI Paths { get; set; }
        public IPlayniteInfoAPI ApplicationInfo { get; set; }
        public IWebViewFactory WebViews { get; set; }
        public IResourceProvider Resources { get; set; }
        public INotificationsAPI Notifications { get; set; }
        public IUriHandlerAPI UriHandler { get; set; }
        public IPlayniteSettingsAPI ApplicationSettings { get; set; }
        public IAddons Addons { get; set; }
        public IEmulationAPI Emulation { get; set; }

        public PlayniteAPI()
        {
        }

        public string ExpandGameVariables(Game game, string inputString)
        {
            return RootApi.ExpandGameVariables(game, inputString);
        }

        public string ExpandGameVariables(Game game, string inputString, string emulatorDir)
        {
            return RootApi.ExpandGameVariables(game, inputString, emulatorDir);
        }

        public GameAction ExpandGameVariables(Game game, GameAction action)
        {
            return RootApi.ExpandGameVariables(game, action);
        }

        public void StartGame(Guid gameId)
        {
            RootApi.StartGame(gameId);
        }

        public void StartGameAction(Guid gameId, GameAction action)
        {
            RootApi.StartGameAction(gameId, action);
        }

        public void InstallGame(Guid gameId)
        {
            RootApi.InstallGame(gameId);
        }

        public void UninstallGame(Guid gameId)
        {
            RootApi.UninstallGame(gameId);
        }

        public void AddCustomElementSupport(Plugin source, AddCustomElementSupportArgs args)
        {
            RootApi.AddCustomElementSupport(source, args);
        }

        public void AddSettingsSupport(Plugin source, AddSettingsSupportArgs args)
        {
            RootApi.AddSettingsSupport(source, args);
        }

        public void AddConvertersSupport(Plugin source, AddConvertersSupportArgs args)
        {
            RootApi.AddConvertersSupport(source, args);
        }

        public List<GamepadController> GetConnectedControllers()
        {
            return RootApi.GetConnectedControllers();
        }

        public IReadOnlyList<IGamepad> GetConnectedControllers2()
        {
            return RootApi.GetConnectedControllers2();
        }

        public void ShutdownPlaynite()
        {
            RootApi.ShutdownPlaynite();
        }

        public void RestartPlaynite()
        {
            RootApi.RestartPlaynite();
        }

        public void RestartPlayniteInSafeMode()
        {
            RootApi.RestartPlayniteInSafeMode();
        }

        public void SwitchMode()
        {
            RootApi.SwitchMode();
        }

        public void ShutdownSystem()
        {
            RootApi.ShutdownSystem();
        }

        public void HibernateSystem()
        {
            RootApi.HibernateSystem();
        }

        public void SleepSystem()
        {
            RootApi.SleepSystem();
        }

        public void RestartSystem()
        {
            RootApi.RestartSystem();
        }

        public void LockSystem()
        {
            RootApi.LockSystem();
        }

        public void LogoutUser()
        {
            RootApi.LogoutUser();
        }
    }
}