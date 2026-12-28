using NUnit.Framework;
using Playnite.Common;
using Playnite.Controllers;
using Playnite.Scripting.PowerShell;
using Playnite.SDK;
using Playnite.SDK.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Playnite.Tests
{
    [TestFixture]
    public class GamesEditorTests
    {
        private const string executeScriptActionTestFileName = "test.txt";

        [Test]
        public void ExecuteScriptActionPowerShellTest()
        {
            using (var runtime = new PowerShellRuntime("test"))
            ExecuteScriptActionTest(runtime, $"'PowerShell' | Out-File {executeScriptActionTestFileName}");
        }

        public void ExecuteScriptActionTest(PowerShellRuntime runtime, string script)
        {
            using (var tempDir = TempDirectory.Create())
            {
                var game = new Game()
                {
                    InstallDirectory = tempDir.TempPath
                };

                var editor = new GamesEditor(null, new GameControllerFactory(null), new PlayniteSettings(), null, null, new TestPlayniteApplication(), null);
                editor.ExecuteScriptAction(runtime, script, game, true, false, GameScriptType.None);
                var testPath = Path.Combine(tempDir.TempPath, executeScriptActionTestFileName);
                var content = File.ReadAllText(testPath);
                Assert.AreEqual("PowerShell", content.Trim());
            }
        }

        [Test]
        public void SetCompletionStatusModifiedDateTest()
        {
            using (var db = new GameDbTestWrapper())
            {
                var editor = new GamesEditor(db.DB, new GameControllerFactory(null), new PlayniteSettings(), null, null, new TestPlayniteApplication(), null);
                var oldDate = new DateTime(2020, 1, 1);
                var status = new CompletionStatus("Test status");
                var game = new Game("Test game");
                db.DB.Games.Add(game);

                // Changing the status should update the date
                game.Modified = oldDate;
                editor.SetCompletionStatus(game, status);
                Assert.AreEqual(status.Id, db.DB.Games[game.Id].CompletionStatusId);
                Assert.Greater(db.DB.Games[game.Id].Modified, oldDate);

                // Setting the same status again should not
                game.Modified = oldDate;
                editor.SetCompletionStatus(game, status);
                Assert.AreEqual(oldDate, game.Modified);
            }
        }

        [Test]
        public void SetFavoriteGamesModifiedDateTest()
        {
            using (var db = new GameDbTestWrapper())
            {
                var editor = new GamesEditor(db.DB, new GameControllerFactory(null), new PlayniteSettings(), null, null, new TestPlayniteApplication(), null);
                var oldDate = new DateTime(2020, 1, 1);
                var game1 = new Game("Not favorite");
                var game2 = new Game("Already favorite") { Favorite = true };
                db.DB.Games.Add(game1);
                db.DB.Games.Add(game2);
                game1.Modified = oldDate;
                game2.Modified = oldDate;

                editor.SetFavoriteGames(new List<Game> { game1, game2 }, true);

                Assert.IsTrue(db.DB.Games[game1.Id].Favorite);
                Assert.Greater(db.DB.Games[game1.Id].Modified, oldDate);
                Assert.AreEqual(oldDate, db.DB.Games[game2.Id].Modified);
            }
        }
    }
}
