using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Playnite.SDK
{
    /// <summary>
    /// Represents Playnite's application mode.
    /// </summary>
    public enum ApplicationMode
    {
        /// <summary>
        /// Desktop application mode.
        /// </summary>
        [Description("Desktop")]
        Desktop,

        /// <summary>
        /// Fullscreen application mode.
        /// </summary>
        [Description("Fullscreen")]
        Fullscreen
    }

    /// <summary>
    /// Respresents reasons for application shutdown.
    /// </summary>
    public enum AppShutdownMode
    {
        /// <summary>
        /// Standard application shutdown.
        /// </summary>
        Shutdown,
        /// <summary>
        /// App is shutting down to restart itself in the same mode.
        /// </summary>
        Restart,
        /// <summary>
        /// App is shutting down to restart in different mode.
        /// </summary>
        ModeSwitch
    }
}
