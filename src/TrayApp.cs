using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Blackout
{
    // The tray icon and its menu. Wires the shortcut keys to the black covers.
    internal sealed class TrayApp : ApplicationContext
    {
        private readonly NotifyIcon tray = new NotifyIcon();
        private readonly HotkeyWindow hotkeys = new HotkeyWindow();
        private readonly Timer sleepTimer = new Timer();
        private readonly Blackouter blackouter;
        private readonly ToolStripMenuItem blackoutItem = new ToolStripMenuItem("Black out screens\tCtrl+Alt+B");
        private readonly ToolStripMenuItem dimItem = new ToolStripMenuItem("Dim screens\tCtrl+Alt+D");
        private readonly ToolStripMenuItem dimLevelMenu = new ToolStripMenuItem("Dim level");
        private readonly ToolStripMenuItem screensMenu = new ToolStripMenuItem("Screens to cover");
        private readonly ToolStripMenuItem autostartItem = new ToolStripMenuItem("Start with Windows");

        public TrayApp()
        {
            blackouter = new Blackouter(hotkeys);
            hotkeys.Pressed += OnHotkey;
            sleepTimer.Interval = 1000;
            sleepTimer.Tick += delegate { sleepTimer.Stop(); hotkeys.SleepMonitors(); };
            SystemEvents.DisplaySettingsChanged += delegate { blackouter.Refresh(); };

            tray.Icon = MakeIcon();
            tray.Text = "Blackout (Ctrl+Alt+B / Ctrl+Alt+D)";
            tray.ContextMenuStrip = BuildMenu();
            tray.MouseClick += delegate(object s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) LeftClick(); };
            tray.Visible = true;

            bool okBlackout = hotkeys.RegisterToggle();
            bool okDim = hotkeys.RegisterDim();
            ShowStartupTip(okBlackout, okDim);
        }

        private void ShowStartupTip(bool okBlackout, bool okDim)
        {
            if (okBlackout && okDim)
            {
                tray.ShowBalloonTip(4000, "Blackout is running",
                    "Ctrl + Alt + B blacks out your screens (Esc exits). Ctrl + Alt + D dims them while keeping apps clickable.",
                    ToolTipIcon.Info);
                return;
            }
            tray.ShowBalloonTip(4000, "Blackout is running",
                "Another app already uses one of the shortcuts. Right-click this tray icon to black out or dim your screens.",
                ToolTipIcon.Warning);
        }

        private ContextMenuStrip BuildMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            string version = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
            menu.Items.Add(new ToolStripMenuItem("Blackout " + version) { Enabled = false });
            menu.Items.Add(new ToolStripSeparator());
            blackoutItem.Click += delegate { Toggle(CoverMode.Blackout); };
            dimItem.Click += delegate { Toggle(CoverMode.Dim); };
            menu.Items.Add(blackoutItem);
            menu.Items.Add(dimItem);
            menu.Items.Add(dimLevelMenu);
            menu.Items.Add(screensMenu);
            menu.Items.Add("Turn screens fully off (any mouse move wakes them)", null, delegate { sleepTimer.Start(); });
            menu.Items.Add(new ToolStripSeparator());
            autostartItem.Click += delegate { Settings.Autostart = !Settings.Autostart; };
            menu.Items.Add(autostartItem);
            menu.Items.Add("Exit", null, delegate { ExitThread(); });
            menu.Opening += delegate { RefreshMenu(); };
            return menu;
        }

        private void RefreshMenu()
        {
            blackoutItem.Checked = (blackouter.Mode == CoverMode.Blackout);
            dimItem.Checked = (blackouter.Mode == CoverMode.Dim);
            autostartItem.Checked = Settings.Autostart;
            FillDimLevelMenu();
            FillScreensMenu();
        }

        private void FillDimLevelMenu()
        {
            dimLevelMenu.DropDownItems.Clear();
            foreach (int preset in Settings.DimPresets)
            {
                int level = preset;
                ToolStripMenuItem item = new ToolStripMenuItem(level + "% dark");
                item.Checked = (blackouter.DimLevel == level);
                item.Click += delegate { PickDimLevel(level); };
                dimLevelMenu.DropDownItems.Add(item);
            }
        }

        private void PickDimLevel(int level)
        {
            Settings.DimLevel = level;
            blackouter.SetDimLevel(level);
        }

        private void FillScreensMenu()
        {
            screensMenu.DropDownItems.Clear();
            int number = 1;
            foreach (Screen screen in Screen.AllScreens)
            {
                string name = screen.DeviceName;
                string label = "Screen " + number++ + "  (" + screen.Bounds.Width + " x " + screen.Bounds.Height
                    + (screen.Primary ? ", main)" : ")");
                ToolStripMenuItem item = new ToolStripMenuItem(label);
                item.Checked = !blackouter.Skipped.Contains(name);
                item.Click += delegate { FlipScreen(name); };
                screensMenu.DropDownItems.Add(item);
            }
        }

        private void FlipScreen(string name)
        {
            if (!blackouter.Skipped.Remove(name)) blackouter.Skipped.Add(name);
            Settings.SaveSkipped(blackouter.Skipped);
            blackouter.Refresh();
        }

        private void OnHotkey(int id)
        {
            if (id == HotkeyWindow.ToggleId) Toggle(CoverMode.Blackout);
            else if (id == HotkeyWindow.DimId) Toggle(CoverMode.Dim);
            else if (id == HotkeyWindow.EscapeId) blackouter.TurnOff();
        }

        private void LeftClick()
        {
            if (blackouter.IsOn) { blackouter.TurnOff(); return; }
            Toggle(CoverMode.Blackout);
        }

        private void Toggle(CoverMode target)
        {
            if (blackouter.Mode == target) { blackouter.TurnOff(); return; }
            if (!blackouter.TurnOn(target))
                tray.ShowBalloonTip(4000, "No screens ticked",
                    "Right-click this icon and tick at least one screen under 'Screens to cover'.", ToolTipIcon.Warning);
        }

        private static Icon MakeIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                using (Pen outline = new Pen(Color.White, 2.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.FillRectangle(Brushes.Black, 3, 5, 26, 17);
                    g.DrawRectangle(outline, 3, 5, 26, 17);
                    g.DrawLine(outline, 16, 22, 16, 27);
                    g.DrawLine(outline, 9, 28, 23, 28);
                }
                return Icon.FromHandle(bmp.GetHicon());
            }
        }

        protected override void ExitThreadCore()
        {
            blackouter.TurnOff();
            tray.Visible = false;
            tray.Dispose();
            hotkeys.Dispose();
            base.ExitThreadCore();
        }
    }
}
