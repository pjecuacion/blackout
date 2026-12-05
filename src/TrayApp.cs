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
        private readonly ToolStripMenuItem screensMenu = new ToolStripMenuItem("Screens to black out");
        private readonly ToolStripMenuItem autostartItem = new ToolStripMenuItem("Start with Windows");

        public TrayApp()
        {
            blackouter = new Blackouter(hotkeys);
            hotkeys.Pressed += OnHotkey;
            sleepTimer.Interval = 1000;
            sleepTimer.Tick += delegate { sleepTimer.Stop(); hotkeys.SleepMonitors(); };
            SystemEvents.DisplaySettingsChanged += delegate { blackouter.Refresh(); };

            tray.Icon = MakeIcon();
            tray.Text = "Blackout (Ctrl+Alt+B)";
            tray.ContextMenuStrip = BuildMenu();
            tray.MouseClick += delegate(object s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) Toggle(); };
            tray.Visible = true;

            bool ok = hotkeys.RegisterToggle();
            tray.ShowBalloonTip(4000, "Blackout is running", ok
                ? "Press Ctrl + Alt + B to black out your screens. Press it again (or Esc) to bring them back."
                : "Another app already uses Ctrl + Alt + B. Click this tray icon to black out instead; Esc brings the screens back.",
                ok ? ToolTipIcon.Info : ToolTipIcon.Warning);
        }

        private ContextMenuStrip BuildMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            string version = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
            menu.Items.Add(new ToolStripMenuItem("Blackout " + version) { Enabled = false });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Black out screens\tCtrl+Alt+B", null, delegate { Toggle(); });
            menu.Items.Add(screensMenu);
            menu.Items.Add("Turn screens fully off (any mouse move wakes them)", null, delegate { sleepTimer.Start(); });
            menu.Items.Add(new ToolStripSeparator());
            autostartItem.Click += delegate { Settings.Autostart = !Settings.Autostart; };
            menu.Items.Add(autostartItem);
            menu.Items.Add("Exit", null, delegate { ExitThread(); });
            menu.Opening += delegate { autostartItem.Checked = Settings.Autostart; FillScreensMenu(); };
            return menu;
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
            if (id == HotkeyWindow.ToggleId) Toggle();
            else if (id == HotkeyWindow.EscapeId) blackouter.TurnOff();
        }

        private void Toggle()
        {
            if (blackouter.IsOn) { blackouter.TurnOff(); return; }
            if (!blackouter.TurnOn())
                tray.ShowBalloonTip(4000, "No screens ticked",
                    "Right-click this icon and tick at least one screen under 'Screens to black out'.", ToolTipIcon.Warning);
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
