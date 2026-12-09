namespace OnisogoTogloom
{
    partial class Dun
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
            picDun1 = new PictureBox();
            picDun2 = new PictureBox();
            picDun3 = new PictureBox();
            picDun4 = new PictureBox();
            picDun5 = new PictureBox();
            btnDahin = new Button();
            btnNuur = new Button();
            ((System.ComponentModel.ISupportInitialize)picDun1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDun2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDun3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDun4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDun5).BeginInit();
            SuspendLayout();
            // 
            // picDun1
            // 
            picDun1.Anchor = AnchorStyles.None;
            picDun1.BackgroundImage = Properties.Resources.od_saaral;
            picDun1.BackgroundImageLayout = ImageLayout.Zoom;
            picDun1.Image = Properties.Resources.od_saaral;
            picDun1.Location = new Point(110, 200);
            picDun1.Name = "picDun1";
            picDun1.Size = new Size(140, 140);
            picDun1.SizeMode = PictureBoxSizeMode.Zoom;
            picDun1.TabIndex = 0;
            picDun1.TabStop = false;
            // 
            // picDun2
            // 
            picDun2.Anchor = AnchorStyles.None;
            picDun2.BackgroundImage = Properties.Resources.od_saaral;
            picDun2.BackgroundImageLayout = ImageLayout.Zoom;
            picDun2.Location = new Point(270, 200);
            picDun2.Name = "picDun2";
            picDun2.Size = new Size(140, 140);
            picDun2.SizeMode = PictureBoxSizeMode.Zoom;
            picDun2.TabIndex = 0;
            picDun2.TabStop = false;
            // 
            // picDun3
            // 
            picDun3.Anchor = AnchorStyles.None;
            picDun3.BackgroundImage = Properties.Resources.od_saaral;
            picDun3.BackgroundImageLayout = ImageLayout.Zoom;
            picDun3.Location = new Point(430, 200);
            picDun3.Name = "picDun3";
            picDun3.Size = new Size(140, 140);
            picDun3.SizeMode = PictureBoxSizeMode.Zoom;
            picDun3.TabIndex = 0;
            picDun3.TabStop = false;
            // 
            // picDun4
            // 
            picDun4.Anchor = AnchorStyles.None;
            picDun4.BackgroundImage = Properties.Resources.od_saaral;
            picDun4.BackgroundImageLayout = ImageLayout.Zoom;
            picDun4.Location = new Point(590, 200);
            picDun4.Name = "picDun4";
            picDun4.Size = new Size(140, 140);
            picDun4.SizeMode = PictureBoxSizeMode.Zoom;
            picDun4.TabIndex = 0;
            picDun4.TabStop = false;
            // 
            // picDun5
            // 
            picDun5.Anchor = AnchorStyles.None;
            picDun5.BackgroundImage = Properties.Resources.od_saaral;
            picDun5.BackgroundImageLayout = ImageLayout.Zoom;
            picDun5.Location = new Point(750, 200);
            picDun5.Name = "picDun5";
            picDun5.Size = new Size(140, 140);
            picDun5.SizeMode = PictureBoxSizeMode.Zoom;
            picDun5.TabIndex = 0;
            picDun5.TabStop = false;
            // 
            // btnDahin
            // 
            btnDahin.Anchor = AnchorStyles.None;
            btnDahin.BackgroundImage = Properties.Resources.dahin;
            btnDahin.BackgroundImageLayout = ImageLayout.Zoom;
            btnDahin.DialogResult = DialogResult.Retry;
            btnDahin.FlatAppearance.BorderSize = 0;
            btnDahin.FlatStyle = FlatStyle.Flat;
            btnDahin.Location = new Point(350, 420);
            btnDahin.Name = "btnDahin";
            btnDahin.Size = new Size(120, 120);
            btnDahin.TabIndex = 1;
            btnDahin.UseVisualStyleBackColor = true;
            // 
            // btnNuur
            // 
            btnNuur.Anchor = AnchorStyles.None;
            btnNuur.BackgroundImage = Properties.Resources.nuur;
            btnNuur.BackgroundImageLayout = ImageLayout.Zoom;
            btnNuur.DialogResult = DialogResult.Cancel;
            btnNuur.FlatAppearance.BorderSize = 0;
            btnNuur.FlatStyle = FlatStyle.Flat;
            btnNuur.Location = new Point(530, 420);
            btnNuur.Name = "btnNuur";
            btnNuur.Size = new Size(120, 120);
            btnNuur.TabIndex = 1;
            btnNuur.UseVisualStyleBackColor = true;
            // 
            // Dun
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(978, 644);
            Controls.Add(btnNuur);
            Controls.Add(btnDahin);
            Controls.Add(picDun5);
            Controls.Add(picDun4);
            Controls.Add(picDun3);
            Controls.Add(picDun2);
            Controls.Add(picDun1);
            Name = "Dun";
            Text = "Dun";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)picDun1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDun2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDun3).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDun4).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDun5).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picDun1;
        private PictureBox picDun2;
        private PictureBox picDun3;
        private PictureBox picDun4;
        private PictureBox picDun5;
        private Button btnDahin;
        private Button btnNuur;
    }
}