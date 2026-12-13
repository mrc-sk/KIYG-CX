using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace KIYG_CX
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();

            glowTimer = new System.Windows.Forms.Timer();
            glowTimer.Interval = 16;
            glowTimer.Tick += (_, _) =>
            {
                glowAngle = (glowAngle + 1f) % 360f;
                panel1.Invalidate();
            };
            glowTimer.Start();

            label5.Text = "一言加载失败"; // 默认文字

            hitokotoTimer = new System.Windows.Forms.Timer();
            hitokotoTimer.Interval = 60000;
            hitokotoTimer.Tick += async (s, e) =>
            {
                // 停掉，防止上次还没返回时又触发下一次
                hitokotoTimer.Stop();
                try
                {
                    await RefreshHitokotoAsync();
                }
                finally
                {
                    if (!IsDisposed)
                        hitokotoTimer.Start();
                }
            };
            hitokotoTimer.Start();

            // 启动时先加载一次
            _ = RefreshHitokotoAsync();

            FormClosed += (_, _) =>
            {
                glowTimer.Stop();
                hitokotoTimer.Stop();
                glowTimer.Dispose();
                hitokotoTimer.Dispose();
            };
        }

        private System.Windows.Forms.Timer hitokotoTimer;

        private System.Windows.Forms.Timer glowTimer;
        private float glowAngle = 0f;

        public float GetGlowAngle()
        {
            return glowAngle;
        }

        private readonly Color[] glowColors = {
    Color.FromArgb(201, 168, 240),
    Color.FromArgb(175, 197, 240),
    Color.FromArgb(127, 190, 224)
};

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            var bounds = panel1.ClientRectangle;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new LinearGradientBrush(
                bounds, glowColors[0], glowColors[2], glowAngle))
            {
                brush.InterpolationColors = new ColorBlend
                {
                    Colors = new[] { glowColors[0], glowColors[1], glowColors[2], glowColors[0] },
                    Positions = new[] { 0f, 0.33f, 0.66f, 1f }
                };
                e.Graphics.FillRectangle(brush, bounds);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private async Task RefreshHitokotoAsync()
        {
            string text = await LoadHitokoto();

            if (IsDisposed)
                return;

            if (InvokeRequired)
                await InvokeAsync(new Action(() => label5.Text = text));
            else
                label5.Text = text;
        }

        private async Task<string> LoadHitokoto()
        {
            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    string url = "https://v1.hitokoto.cn/?max_length=15&encode=text";
                    return (await client.GetStringAsync(url)).Trim();
                }
            }
            catch
            {
                return "一言加载失败";
            }
        }
    }
}
