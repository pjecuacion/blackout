using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Blackout
{
    internal enum CoverMode
    {
        Off,
        Blackout,
        Dim
    }

    // Turns the black or dim covers on and off.
    internal sealed class Blackouter
    {
        private const string Hint = "Blackout is on.  Press Ctrl + Alt + B or Esc to bring your screens back.";

        private readonly List<BlackoutForm> covers = new List<BlackoutForm>();
        private readonly HotkeyWindow hotkeys;
        private readonly Timer deepTimer = new Timer();
        private CoverMode mode = CoverMode.Off;

        public HashSet<string> Skipped = Settings.LoadSkipped();
        public int DimLevel = Settings.DimLevel;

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

        public CoverMode Mode { get { return mode; } }
        public bool IsOn { get { return mode != CoverMode.Off; } }

        public bool TurnOn()
        {
            return TurnOn(CoverMode.Blackout);
        }

        // Returns false when every screen is unticked, so there is nothing to cover.
        public bool TurnOn(CoverMode target)
        {
            if (target == CoverMode.Off) { TurnOff(); return true; }
            if (mode == target) return true;
            if (IsOn) TurnOff();

            bool isDim = (target == CoverMode.Dim);
            double opacity = isDim ? DimLevel / 100.0 : 1.0;
            foreach (Screen screen in Screen.AllScreens)
            {
                if (Skipped.Contains(screen.DeviceName)) continue;
                string hint = (!isDim && covers.Count == 0) ? Hint : null;
                BlackoutForm cover = new BlackoutForm(screen.Bounds, hint, opacity, isDim);
                covers.Add(cover);
                cover.Show();
            }
            if (covers.Count == 0) return false;

            mode = target;
            if (!isDim)
            {
                Cursor.Hide();
                if (AllScreensCovered()) deepTimer.Start();
                hotkeys.SetEscape(true);
            }
            // Stop Windows from sleeping the screens (and reshuffling windows) mid-take.
            Native.SetThreadExecutionState(Native.ES_CONTINUOUS | Native.ES_DISPLAY_REQUIRED);
            return true;
        }

        public void SetDimLevel(int percent)
        {
            DimLevel = percent;
            if (mode != CoverMode.Dim) return;
            double opacity = percent / 100.0;
            foreach (BlackoutForm cover in covers) cover.SetOpacity(opacity);
        }

        public void TurnOff()
        {
            if (!IsOn) return;
            bool wasBlackout = (mode == CoverMode.Blackout);
            deepTimer.Stop();
            DeepBlack.Set(false);
            foreach (BlackoutForm cover in covers)
            {
                cover.Close();
                cover.Dispose();
            }
            covers.Clear();
            mode = CoverMode.Off;
            if (wasBlackout)
            {
                Cursor.Show();
                hotkeys.SetEscape(false);
            }
            Native.SetThreadExecutionState(Native.ES_CONTINUOUS);
        }

        // A screen was plugged in, removed or resized: rebuild the covers.
        public void Refresh()
        {
            if (!IsOn) return;
            CoverMode previous = mode;
            TurnOff();
            TurnOn(previous);
        }
    }
}
