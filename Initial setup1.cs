namespace KIYG_CX
{
    public partial class Initialsetup1 : Form
    {
        public Initialsetup1()
        {
            InitializeComponent();
        }

        private async void panel1_Paint(object sender, PaintEventArgs e)
        {


        }

        private async void uiButton1_Click_1(object sender, EventArgs e)
        {
            while (this.Opacity > 0)
            {
                this.Opacity -= 0.08;
                await Task.Delay(16);
            }

            // 打开 setup2，位置大小完全重合
            var setup2 = new Initial_setup2(); // 类名按你实际生成改
            setup2.StartPosition = FormStartPosition.Manual;
            setup2.Location = this.Location;
            setup2.Size = this.Size;
            setup2.Opacity = 0;
            setup2.FormClosed += (_, _) => this.Close();
            setup2.Show();

            // setup2 淡入
            while (setup2.Opacity < 1.0)
            {
                setup2.Opacity += 0.08;
                await Task.Delay(16);
            }

            this.Hide();
        }
    }
}
