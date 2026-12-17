using System;
using System.Drawing;
using System.Windows.Forms;

namespace Blackout
{
    // One black window that covers one screen (solid for blackout, or
    // semi-transparent and click-through for dim). Never takes focus.
    internal sealed class BlackoutForm : Form
    {
        private readonly Timer hintTimer = new Timer();
        private readonly Timer topTimer = new Timer();
        private readonly Rectangle target;
        private readonly bool clickThrough;
        private string hint;

        public BlackoutForm(Rectangle bounds, string hintText, double opacity, bool clickThrough)
        {
            target = bounds;
            hint = hintText;
            this.clickThrough = clickThrough;
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = bounds;
            BackColor = Color.Black;
            Opacity = opacity;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            hintTimer.Interval = 3000;
            hintTimer.Tick += delegate { ClearHint(); };
            // Other always-on-top windows (overlays, widgets) can pop above the
            // cover, so keep pushing it back to the very top.
            topTimer.Interval = 250;
            topTimer.Tick += delegate { StayOnTop(); };
        }

        public void SetOpacity(double opacity)
        {
            Opacity = opacity;
        }

        private void StayOnTop()
        {
            Native.SetWindowPos(Handle, Native.HWND_TOPMOST, target.X, target.Y, target.Width, target.Height,
                Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_TOPMOST | Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE;
                if (clickThrough) cp.ExStyle |= Native.WS_EX_TRANSPARENT | Native.WS_EX_LAYERED;
                return cp;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            StayOnTop();
            topTimer.Start();
            if (hint != null) hintTimer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (hint == null) return;
            using (Font font = new Font("Segoe UI", 16f))
                TextRenderer.DrawText(e.Graphics, hint, font, ClientRectangle, Color.FromArgb(90, 90, 90),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void ClearHint()
        {
            hintTimer.Stop();
            hint = null;
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { hintTimer.Dispose(); topTimer.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
