using System;
using System.Windows.Forms;

namespace Blackout
{
    // Hidden window that listens for the global keyboard shortcuts.
    internal sealed class HotkeyWindow : NativeWindow, IDisposable
    {
        public const int ToggleId = 1;
        public const int EscapeId = 2;
        public const int DimId = 3;

        public event Action<int> Pressed;

        public HotkeyWindow()
        {
            CreateHandle(new CreateParams());
        }

        public bool RegisterToggle()
        {
            uint mods = Native.MOD_CONTROL | Native.MOD_ALT | Native.MOD_NOREPEAT;
            return Native.RegisterHotKey(Handle, ToggleId, mods, Native.VK_B);
        }

        public bool RegisterDim()
        {
            uint mods = Native.MOD_CONTROL | Native.MOD_ALT | Native.MOD_NOREPEAT;
            return Native.RegisterHotKey(Handle, DimId, mods, Native.VK_D);
        }

        // Esc is only grabbed while the screens are black, as a safety exit.
        public void SetEscape(bool on)
        {
            if (on) Native.RegisterHotKey(Handle, EscapeId, Native.MOD_NOREPEAT, Native.VK_ESCAPE);
            else Native.UnregisterHotKey(Handle, EscapeId);
        }

        public void SleepMonitors()
        {
            Native.PostMessage(Handle, Native.WM_SYSCOMMAND, new IntPtr(Native.SC_MONITORPOWER), new IntPtr(2));
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_HOTKEY && Pressed != null) Pressed(m.WParam.ToInt32());
            base.WndProc(ref m);
        }

        public void Dispose()
        {
            Native.UnregisterHotKey(Handle, ToggleId);
            Native.UnregisterHotKey(Handle, DimId);
            Native.UnregisterHotKey(Handle, EscapeId);
            DestroyHandle();
        }
    }
}
