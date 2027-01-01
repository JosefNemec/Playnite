using CommandLine;
using NUnit.Framework;

namespace Playnite.Tests
{
    [TestFixture]
    public class CmdLineOptionsTests
    {
        private static CmdLineOptions GetRestartedOptions(CmdLineOptions options)
        {
            options.Backup = "backup.json";
            var args = options.GetPostBackupOptions().ToString().Split(' ');
            CmdLineOptions result = null;
            Parser.Default.ParseArguments<CmdLineOptions>(args).WithParsed(a => result = a);
            Assert.IsNotNull(result);
            Assert.IsNull(result.Backup);
            return result;
        }

        [Test]
        public void PostBackupOptionsKeepStartupActionTest()
        {
            var uri = "playnite://playnite/start/4b2a7b1c-6f0c-4a55-9d3e-0d6b7a1f2c11";
            Assert.AreEqual(uri, GetRestartedOptions(new CmdLineOptions { UriData = uri }).UriData);
            Assert.AreEqual("test.pext", GetRestartedOptions(new CmdLineOptions { InstallExtension = "test.pext" }).InstallExtension);

            var options = GetRestartedOptions(new CmdLineOptions { Start = "gameid", ActionIndex = 0 });
            Assert.AreEqual("gameid", options.Start);
            Assert.AreEqual(0, options.ActionIndex);

            options = GetRestartedOptions(new CmdLineOptions { Start = "gameid" });
            Assert.IsNull(options.ActionIndex);
        }

        [Test]
        public void PostBackupOptionsKeepStartupModeTest()
        {
            var options = GetRestartedOptions(new CmdLineOptions
            {
                StartClosedToTray = true,
                HideSplashScreen = true,
                StartInFullscreen = true
            });

            Assert.IsTrue(options.StartClosedToTray);
            Assert.IsTrue(options.HideSplashScreen);
            Assert.IsTrue(options.StartInFullscreen);
        }
    }
}
