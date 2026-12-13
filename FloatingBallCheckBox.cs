using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace KIYG_CX
{
    public enum FloatingBallDirection
    {
        None,
        Vertical,
        Horizontal
    }

    public class FloatingBallCheckBox : Control
    {
        private const int UncheckedWidth = 50;
        private const int CheckedWidthIncrease = 90;
        private const float AnimationStep = 0.05f;

        private readonly System.Windows.Forms.Timer _floatTimer;
        private Control? _subscribedParent;
        private FloatingBallDirection _floatingDirection = FloatingBallDirection.Vertical;
        private bool _checked;
        private string _ballText = string.Empty;
        private Color _uncheckedColor = Color.Gray;
        private Color _checkedColor = Color.FromArgb(29, 200, 238);
        private Color _currentColor = Color.Gray;
        private int _floatingAmplitude = 8;
        private int _floatingOriginX;
        private int _floatingOriginY;
        private int _uncheckedWidth = UncheckedWidth;
        private float _floatingPhase;
        private bool _updatingFloatingPosition;
        private bool _animatingWidth;
        private CancellationTokenSource? _animationCancellation;

        public FloatingBallCheckBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);
            DoubleBuffered = true;
            Size = new Size(UncheckedWidth, UncheckedWidth);
            MinimumSize = new Size(UncheckedWidth, UncheckedWidth);
            TabStop = false;

            _floatTimer = new System.Windows.Forms.Timer { Interval = 30 };
            _floatTimer.Tick += FloatTimer_Tick;
            UpdateShapeRegion();
        }

        [DefaultValue(false)]
        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked == value)
                    return;

                _checked = value;
                CheckedChanged?.Invoke(this, EventArgs.Empty);
                _ = AnimateToStateAsync(value);
                Invalidate();
            }
        }

        [DefaultValue("")]
        public string BallText
        {
            get => _ballText;
            set
            {
                _ballText = value ?? string.Empty;
                Invalidate();
            }
        }

        [DefaultValue(typeof(Color), "Gray")]
        public Color UncheckedColor
        {
            get => _uncheckedColor;
            set
            {
                _uncheckedColor = value;
                if (!_checked)
                    _ = AnimateToStateAsync(false);
            }
        }

        [DefaultValue(typeof(Color), "29, 200, 238")]
        public Color CheckedColor
        {
            get => _checkedColor;
            set
            {
                _checkedColor = value;
                if (_checked)
                    _ = AnimateToStateAsync(true);
            }
        }

        [DefaultValue(8)]
        public int FloatingAmplitude
        {
            get => _floatingAmplitude;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Floating amplitude cannot be negative.");

                _floatingAmplitude = value;
                ResetFloatingOrigin();
            }
        }

        [DefaultValue(FloatingBallDirection.Vertical)]
        public FloatingBallDirection FloatingDirection
        {
            get => _floatingDirection;
            set
            {
                if (!Enum.IsDefined(value))
                    throw new ArgumentOutOfRangeException(nameof(value));

                _floatingDirection = value;
                ResetFloatingOrigin();
                if (IsInDesignMode || Parent is null || value == FloatingBallDirection.None)
                    _floatTimer.Stop();
                else
                    _floatTimer.Start();
            }
        }

        public event EventHandler? CheckedChanged;

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Checked = !Checked;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode is Keys.Space or Keys.Enter)
            {
                Checked = !Checked;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }

            base.OnKeyDown(e);
        }

        protected override void OnParentChanged(EventArgs e)
        {
            if (_subscribedParent is not null)
                _subscribedParent.Resize -= Parent_Resize;

            base.OnParentChanged(e);
            _subscribedParent = Parent;

            if (_subscribedParent is null)
            {
                _floatTimer.Stop();
            }
            else
            {
                _subscribedParent.Resize += Parent_Resize;
                KeepInsideParent();
                ResetFloatingOrigin();
                if (IsInDesignMode || _floatingDirection == FloatingBallDirection.None)
                    _floatTimer.Stop();
                else
                    _floatTimer.Start();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateShapeRegion();

            if (!_animatingWidth && !_checked)
                _uncheckedWidth = Width;
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            if (!_updatingFloatingPosition)
                ResetFloatingOrigin();
        }

        protected override bool ShowFocusCues => false;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CreateRoundedPath(ClientRectangle);
            using var brush = new SolidBrush(_currentColor);
            e.Graphics.FillPath(brush, path);

            var text = string.IsNullOrEmpty(_ballText)
                ? (_checked ? "✓" : "○")
                : _ballText;
            using var textFont = new Font(Font, Font.Style | FontStyle.Bold);
            using var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter
            };
            using var textBrush = new SolidBrush(Color.White);
            e.Graphics.DrawString(text, textFont, textBrush, ClientRectangle, format);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _floatTimer.Stop();
                _floatTimer.Tick -= FloatTimer_Tick;
                _floatTimer.Dispose();
                _animationCancellation?.Cancel();
                _animationCancellation = null;

                if (_subscribedParent is not null)
                {
                    _subscribedParent.Resize -= Parent_Resize;
                    _subscribedParent = null;
                }
            }

            base.Dispose(disposing);
        }

        private async Task AnimateToStateAsync(bool isChecked)
        {
            _animationCancellation?.Cancel();
            var cancellation = new CancellationTokenSource();
            _animationCancellation = cancellation;

            var startColor = _currentColor;
            var targetColor = isChecked ? _checkedColor : _uncheckedColor;
            var startWidth = Width;
            var targetWidth = isChecked ? _uncheckedWidth + CheckedWidthIncrease : _uncheckedWidth;

            try
            {
                for (var progress = AnimationStep; progress <= 1f; progress += AnimationStep)
                {
                    cancellation.Token.ThrowIfCancellationRequested();
                    var easedProgress = progress * progress * (3f - (2f * progress));
                    _currentColor = InterpolateColor(startColor, targetColor, easedProgress);
                    SetAnimatedWidth((int)Math.Round(startWidth + ((targetWidth - startWidth) * easedProgress)));
                    Invalidate();
                    await Task.Delay(16, cancellation.Token);
                }

                _currentColor = targetColor;
                SetAnimatedWidth(targetWidth);
                Invalidate();
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
            }
            finally
            {
                if (ReferenceEquals(_animationCancellation, cancellation))
                    _animationCancellation = null;

                cancellation.Dispose();
            }
        }

        private void SetAnimatedWidth(int width)
        {
            _animatingWidth = true;
            try
            {
                Width = width;
            }
            finally
            {
                _animatingWidth = false;
            }
        }

        private void FloatTimer_Tick(object? sender, EventArgs e)
        {
            if (Parent is null || IsInDesignMode || _floatingDirection == FloatingBallDirection.None)
                return;

            _floatingPhase += 0.06f;
            var offset = (int)Math.Round(Math.Sin(_floatingPhase) * GetEffectiveAmplitude());
            _updatingFloatingPosition = true;
            try
            {
                if (_floatingDirection == FloatingBallDirection.Vertical)
                    Top = Math.Clamp(_floatingOriginY + offset, 0, Math.Max(0, Parent.ClientSize.Height - Height));
                else
                    Left = Math.Clamp(_floatingOriginX + offset, 0, Math.Max(0, Parent.ClientSize.Width - Width));
            }
            finally
            {
                _updatingFloatingPosition = false;
            }
        }

        private bool IsInDesignMode
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                    return true;

                for (Control? control = this; control is not null; control = control.Parent)
                {
                    if (control.Site?.DesignMode == true)
                        return true;
                }

                return false;
            }
        }

        private int GetEffectiveAmplitude()
        {
            if (Parent is null)
                return _floatingAmplitude;

            if (_floatingDirection == FloatingBallDirection.Vertical)
            {
                var maxY = Math.Max(0, Parent.ClientSize.Height - Height);
                return Math.Min(_floatingAmplitude, Math.Max(0, Math.Min(_floatingOriginY, maxY - _floatingOriginY)));
            }

            var maxX = Math.Max(0, Parent.ClientSize.Width - Width);
            return Math.Min(_floatingAmplitude, Math.Max(0, Math.Min(_floatingOriginX, maxX - _floatingOriginX)));
        }

        private void ResetFloatingOrigin()
        {
            _floatingPhase = 0f;
            if (Parent is null)
                return;

            _floatingOriginX = Left;
            _floatingOriginY = Top;
        }

        private void Parent_Resize(object? sender, EventArgs e)
        {
            KeepInsideParent();
            ResetFloatingOrigin();
        }

        private void KeepInsideParent()
        {
            if (Parent is null)
                return;

            Left = Math.Clamp(Left, 0, Math.Max(0, Parent.ClientSize.Width - Width));
            Top = Math.Clamp(Top, 0, Math.Max(0, Parent.ClientSize.Height - Height));
        }

        private void UpdateShapeRegion()
        {
            if (Width <= 0 || Height <= 0)
                return;

            using var path = CreateRoundedPath(ClientRectangle);
            var newRegion = new Region(path);
            var oldRegion = Region;
            Region = newRegion;
            oldRegion?.Dispose();
        }

        private static GraphicsPath CreateRoundedPath(Rectangle bounds)
        {
            var path = new GraphicsPath();
            var diameter = Math.Min(bounds.Height, bounds.Width);
            if (diameter <= 0)
                return path;

            var arcWidth = diameter;
            var arcHeight = diameter;
            path.AddArc(bounds.Left, bounds.Top, arcWidth, arcHeight, 90, 180);
            path.AddArc(bounds.Right - arcWidth, bounds.Top, arcWidth, arcHeight, 270, 180);
            path.CloseFigure();
            return path;
        }

        private static Color InterpolateColor(Color from, Color to, float progress)
        {
            return Color.FromArgb(
                (int)Math.Round(from.A + ((to.A - from.A) * progress)),
                (int)Math.Round(from.R + ((to.R - from.R) * progress)),
                (int)Math.Round(from.G + ((to.G - from.G) * progress)),
                (int)Math.Round(from.B + ((to.B - from.B) * progress)));
        }
    }
}
