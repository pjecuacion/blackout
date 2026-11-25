using System;
using System.Threading;
using System.Windows.Forms;

namespace Blackout
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            bool first;
            using (Mutex mutex = new Mutex(true, "BlackoutApp.SingleInstance", out first))
            {
                if (!first) return; // already running in the tray

                // Use real pixel sizes so each cover fits its screen exactly,
                // even when screens use different scaling.
                try { Native.SetProcessDpiAwarenessContext(new IntPtr(-4)); }
                catch (EntryPointNotFoundException) { }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new TrayApp());
            }
        }
    }
}
