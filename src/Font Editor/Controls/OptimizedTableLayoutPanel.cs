using System;
using System.Windows.Forms;

namespace FontEditor
{
    /// <summary>
    /// An optimized <see cref="TableLayoutPanel"/> that reduces flicker.
    /// </summary>
    public class OptimizedTableLayoutPanel : TableLayoutPanel
    {
        private bool paintSuspended = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="OptimizedTableLayoutPanel"/> class.
        /// </summary>
        public OptimizedTableLayoutPanel()
            : base()
        {
            DoubleBuffered = true;
        }

        // Fallbacks for non-Windows systems
        protected override void OnPaint(PaintEventArgs e)
        {
            if(NativeMethods.IsWindows || !paintSuspended)
                base.OnPaint(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if(NativeMethods.IsWindows || !paintSuspended)
                base.OnPaintBackground(e);
        }

        protected override void OnCellPaint(TableLayoutCellPaintEventArgs e)
        {
            if(NativeMethods.IsWindows || !paintSuspended)
                base.OnCellPaint(e);
        }

        /// <summary>
        /// Resumes redrawing of the control.
        /// </summary>
        public void ResumeRedraw()
        {
            paintSuspended = false;

            if(NativeMethods.IsWindows)
                NativeMethods.SendMessage(Handle, NativeMethods.WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);

            Invalidate(true);
            Update();
        }

        /// <summary>
        /// Temporarily suspends redrawing of the control.
        /// </summary>
        public void SuspendRedraw()
        {
            paintSuspended = true;

            if(NativeMethods.IsWindows)
                NativeMethods.SendMessage(Handle, NativeMethods.WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
        }
    }
}
