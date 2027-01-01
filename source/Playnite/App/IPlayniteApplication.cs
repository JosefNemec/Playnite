using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Playnite.SDK;

namespace Playnite
{
    public interface IPlayniteApplication
    {
        void Quit(AppShutdownMode mode, bool saveSettings);
        void Restart(bool saveSettings);
        void QuitAndStart(AppShutdownMode mode, string path, string arguments, bool asAdmin = false, bool saveSettings = true);
    }
}
