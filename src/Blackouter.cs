using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Blackout
{
    // Turns the black covers on and off.
    internal sealed class Blackouter
    {
        private const string Hint = "Blackout is on.  Press Ctrl + Alt + B or Esc to bring your screens back.";

        private readonly List<BlackoutForm> covers = new List<BlackoutForm>();
        private readonly HotkeyWindow hotkeys;

        public HashSet<string> Skipped = Settings.LoadSkipped();

        private readonly Timer deepTimer = new Timer();

        public Blackouter(HotkeyWindow hotkeys)
        {
            this.hotkeys = hotkeys;
            // Wait until the on-screen hint has faded, then go fully black.
            deepTimer.Interval = 3200;
            deepTimer.Tick += delegate { deepTimer.Stop(); DeepBlack.Set(true); };
        }

        // The deep black covers every screen at once, so it is only used
        // when no screen has been left on.
        private bool AllScreensCovered()
        {
            foreach (Screen screen in Screen.AllScreens)
                if (Skipped.Contains(screen.DeviceName)) return false;
            return true;
        }

        public bool IsOn
        {
            get { return covers.Count > 0; }
        }

        // Returns false when every screen is unticked, so there is nothing to cover.
        public bool TurnOn()
        {
            if (IsOn) return true;
            foreach (Screen screen in Screen.AllScreens)
            {
                if (Skipped.Contains(screen.DeviceName)) continue;
                BlackoutForm cover = new BlackoutForm(screen.Bounds, covers.Count == 0 ? Hint : null);
                covers.Add(cover);
                cover.Show();
            }
            if (!IsOn) return false;
            Cursor.Hide();
            if (AllScreensCovered()) deepTimer.Start();
            hotkeys.SetEscape(true);
            // Stop Windows from sleeping the screens (and reshuffling windows) mid-take.
            Native.SetThreadExecutionState(Native.ES_CONTINUOUS | Native.ES_DISPLAY_REQUIRED);
            return true;
        }

        public void TurnOff()
        {
            if (!IsOn) return;
            deepTimer.Stop();
            DeepBlack.Set(false);
            foreach (BlackoutForm cover in covers)
            {
                cover.Close();
                cover.Dispose();
            }
            covers.Clear();
            Cursor.Show();
            hotkeys.SetEscape(false);
            Native.SetThreadExecutionState(Native.ES_CONTINUOUS);
        }

        // A screen was plugged in, removed or resized: rebuild the covers.
        public void Refresh()
        {
            if (!IsOn) return;
            TurnOff();
            TurnOn();
        }
    }
}
