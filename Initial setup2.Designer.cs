namespace KIYG_CX
{
    partial class Initial_setup2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            floatingBallCheckBox1 = new FloatingBallCheckBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources.bg__1_;
            panel1.Controls.Add(floatingBallCheckBox1);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(802, 450);
            panel1.TabIndex = 0;
            // 
            // floatingBallCheckBox1
            // 
            floatingBallCheckBox1.BallText = "Java";
            floatingBallCheckBox1.CheckedColor = Color.MediumBlue;
            floatingBallCheckBox1.Location = new Point(119, 147);
            floatingBallCheckBox1.MinimumSize = new Size(50, 50);
            floatingBallCheckBox1.Name = "floatingBallCheckBox1";
            floatingBallCheckBox1.Size = new Size(71, 57);
            floatingBallCheckBox1.TabIndex = 3;
            floatingBallCheckBox1.TabStop = false;
            floatingBallCheckBox1.Text = "floatingBallCheckBox1";
            floatingBallCheckBox1.UncheckedColor = Color.LightSlateGray;
            floatingBallCheckBox1.Click += floatingBallCheckBox1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.emoji_512;
            pictureBox1.Location = new Point(379, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(56, 57);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(361, 31);
            label1.TabIndex = 1;
            label1.Text = "第二步·你更偏向于哪些编程语言";
            // 
            // Initial_setup2
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 450);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "Initial_setup2";
            Text = "Initial_setup2";
            Load += Initial_setup2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private FloatingBallCheckBox floatingBallCheckBox1;
    }
}