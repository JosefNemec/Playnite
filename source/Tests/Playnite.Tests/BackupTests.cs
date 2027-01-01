using NUnit.Framework;
using Playnite.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Playnite.Tests
{
    [TestFixture]
    public class BackupTests
    {
        [Test]
        public void RotatingBackupTest()
        {
            using (var temp = TempDirectory.Create())
            {
                void generateBackups()
                {
                    FileSystem.CreateFile(Path.Combine(temp.TempPath, "PlayniteBackup-2021-07-01-01-01-01.zip"));
                    FileSystem.CreateFile(Path.Combine(temp.TempPath, "PlayniteBackup-2021-07-02-01-01-01.zip"));
                    FileSystem.CreateFile(Path.Combine(temp.TempPath, "PlayniteBackup-2021-07-03-01-01-01.zip"));
                }

                var settings = new PlayniteSettings
                {
                    RotatingBackups = 0,
                    AutoBackupEnabled = true,
                    AutoBackupDir = temp.TempPath,
                    AutoBackupIncludeExtensions = true,
                    AutoBackupIncludeExtensionsData = true,
                    AutoBackupIncludeLibFiles = true,
                    AutoBackupIncludeThemes = true
                };

                // No rotating file
                var backupOptions = Backup.GetAutoBackupOptions(settings, temp.TempPath, Path.Combine(temp.TempPath, "lib"));
                generateBackups();
                Backup.BackupData(backupOptions, CancellationToken.None);

                var backups = Directory.GetFiles(temp.TempPath);
                Assert.AreEqual(1, backups.Length);
                StringAssert.AreEqualIgnoringCase(backupOptions.OutputFile, backups[0]);

                // Rotating files: less than existing backups
                backupOptions.RotatingBackups = 1;
                generateBackups();
                Backup.BackupData(backupOptions, CancellationToken.None);

                backups = Directory.GetFiles(temp.TempPath);
                Assert.AreEqual(2, backups.Length);
                StringAssert.AreEqualIgnoringCase(backupOptions.OutputFile, backups[1]);

                // Rotating files: exact to existing backups
                backupOptions.RotatingBackups = 3;
                generateBackups();
                Backup.BackupData(backupOptions, CancellationToken.None);

                backups = Directory.GetFiles(temp.TempPath);
                Assert.AreEqual(4, backups.Length);
                StringAssert.AreEqualIgnoringCase(backupOptions.OutputFile, backups[3]);

                // Rotating files: more than existing backups
                backupOptions.RotatingBackups = 10;
                generateBackups();
                Backup.BackupData(backupOptions, CancellationToken.None);

                backups = Directory.GetFiles(temp.TempPath);
                Assert.AreEqual(4, backups.Length);
                StringAssert.AreEqualIgnoringCase(backupOptions.OutputFile, backups[3]);
            }
        }

        [Test]
        public void OutputFileRotatingBackupTest()
        {
            using var temp = TempDirectory.Create();
            using var temp2 = TempDirectory.Create();

            FileSystem.CreateFile(Path.Combine(temp.TempPath, "PlayniteBackup-2021-07-01-01-01-01.zip"));
            FileSystem.CreateFile(Path.Combine(temp.TempPath, "PlayniteBackup-2021-07-02-01-01-01.zip"));
            FileSystem.CreateFile(Path.Combine(temp.TempPath, "PlayniteBackup-2021-07-03-01-01-01.zip"));

            // Custom file name: rotating backups are kept
            var backupOptions = new BackupOptions
            {
                DataDir = temp2.TempPath,
                LibraryDir = Path.Combine(temp2.TempPath, "lib"),
                OutputFile = Path.Combine(temp.TempPath, "my backup.zip")
            };

            Backup.BackupData(backupOptions, CancellationToken.None);
            Assert.AreEqual(4, Directory.GetFiles(temp.TempPath).Length);

            // Rotating file name: old backups are removed
            backupOptions.OutputFile = Path.Combine(temp.TempPath, "PlayniteBackup-2021-07-04-01-01-01.zip");
            backupOptions.RotatingBackups = 1;
            Backup.BackupData(backupOptions, CancellationToken.None);
            CollectionAssert.AreEquivalent(
                new string[] { "my backup.zip", "PlayniteBackup-2021-07-03-01-01-01.zip", "PlayniteBackup-2021-07-04-01-01-01.zip" },
                Directory.GetFiles(temp.TempPath).Select(a => Path.GetFileName(a)));
        }

        [Test]
        public void FolderCreationTest()
        {
            using var temp = TempDirectory.Create();
            using var temp2 = TempDirectory.Create();

            var backupDir = Path.Combine(temp2.TempPath, "test");
            var settings = new PlayniteSettings
            {
                AutoBackupDir = backupDir,
            };

            var backupOptions = Backup.GetAutoBackupOptions(settings, temp.TempPath, Path.Combine(temp.TempPath, "lib"));
            Backup.BackupData(backupOptions, CancellationToken.None);
            var backups = Directory.GetFiles(backupDir);
            Assert.AreEqual(1, backups.Length);
        }
    }
}
