namespace OnisogoTogloom
{
    partial class Newtreh
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Newtreh));
            flpTemdeg = new FlowLayoutPanel();
            btnBagsh = new Button();
            flpTemdeg.SuspendLayout();
            SuspendLayout();
            // 
            // flpTemdeg
            // 
            flpTemdeg.AutoScroll = true;
            flpTemdeg.BackColor = Color.Transparent;
            flpTemdeg.Controls.Add(btnBagsh);
            flpTemdeg.Dock = DockStyle.Fill;
            flpTemdeg.Location = new Point(0, 0);
            flpTemdeg.Name = "flpTemdeg";
            flpTemdeg.Size = new Size(1000, 700);
            flpTemdeg.TabIndex = 2;
            // 
            // btnBagsh
            // 
            btnBagsh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBagsh.BackgroundImage = (Image)resources.GetObject("btnBagsh.BackgroundImage");
            btnBagsh.BackgroundImageLayout = ImageLayout.Zoom;
            btnBagsh.FlatAppearance.BorderSize = 0;
            btnBagsh.FlatStyle = FlatStyle.Flat;
            btnBagsh.Location = new Point(3, 3);
            btnBagsh.Name = "btnBagsh";
            btnBagsh.Size = new Size(70, 70);
            btnBagsh.TabIndex = 0;
            btnBagsh.UseVisualStyleBackColor = true;
            btnBagsh.Click += btnBagsh_Click_1;
            // 
            // Newtreh
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 700);
            Controls.Add(flpTemdeg);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Newtreh";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Load += NevtrehForm_Load;
            Resize += NevtrehForm_Resize;
            flpTemdeg.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpTemdeg;
        private Button btnBagsh;
    }
}
