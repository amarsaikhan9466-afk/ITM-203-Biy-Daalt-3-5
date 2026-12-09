namespace OnisogoTogloom
{
    partial class Bagsh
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
            tabBagsh = new TabControl();
            tabBurtgel = new TabPage();
            flpSulTemdeg = new FlowLayoutPanel();
            picSongoson = new PictureBox();
            btnBurtgeh = new Button();
            txtNer = new TextBox();
            txtOwog = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tabStat = new TabPage();
            dgvOnisogo = new DataGridView();
            dgvHuuhed = new DataGridView();
            pnlNevtreh = new Panel();
            txtNuutsUg = new TextBox();
            lblNuutsUg = new Label();
            btnNevtreh = new Button();
            txtNevtrehNer = new TextBox();
            lblNevtrehNer = new Label();
            tabBagsh.SuspendLayout();
            tabBurtgel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSongoson).BeginInit();
            tabStat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOnisogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHuuhed).BeginInit();
            pnlNevtreh.SuspendLayout();
            SuspendLayout();
            // 
            // tabBagsh
            // 
            tabBagsh.Controls.Add(tabBurtgel);
            tabBagsh.Controls.Add(tabStat);
            tabBagsh.Dock = DockStyle.Fill;
            tabBagsh.Location = new Point(0, 0);
            tabBagsh.Name = "tabBagsh";
            tabBagsh.SelectedIndex = 0;
            tabBagsh.Size = new Size(1040, 576);
            tabBagsh.TabIndex = 0;
            // 
            // tabBurtgel
            // 
            tabBurtgel.BackColor = Color.White;
            tabBurtgel.Controls.Add(flpSulTemdeg);
            tabBurtgel.Controls.Add(picSongoson);
            tabBurtgel.Controls.Add(txtNer);
            tabBurtgel.Controls.Add(btnBurtgeh);
            tabBurtgel.Controls.Add(txtOwog);
            tabBurtgel.Controls.Add(label3);
            tabBurtgel.Controls.Add(label2);
            tabBurtgel.Controls.Add(label1);
            tabBurtgel.ForeColor = Color.Black;
            tabBurtgel.Location = new Point(4, 41);
            tabBurtgel.Name = "tabBurtgel";
            tabBurtgel.Padding = new Padding(3);
            tabBurtgel.Size = new Size(1032, 531);
            tabBurtgel.TabIndex = 0;
            tabBurtgel.Text = "Хүүхэд бүртгэх";
            // 
            // flpSulTemdeg
            // 
            flpSulTemdeg.AutoSize = true;
            flpSulTemdeg.BorderStyle = BorderStyle.FixedSingle;
            flpSulTemdeg.Location = new Point(320, 30);
            flpSulTemdeg.Name = "flpSulTemdeg";
            flpSulTemdeg.Size = new Size(640, 530);
            flpSulTemdeg.TabIndex = 4;
            // 
            // picSongoson
            // 
            picSongoson.BorderStyle = BorderStyle.FixedSingle;
            picSongoson.Location = new Point(30, 220);
            picSongoson.Name = "picSongoson";
            picSongoson.Size = new Size(150, 150);
            picSongoson.SizeMode = PictureBoxSizeMode.Zoom;
            picSongoson.TabIndex = 3;
            picSongoson.TabStop = false;
            // 
            // btnBurtgeh
            // 
            btnBurtgeh.Location = new Point(30, 400);
            btnBurtgeh.Name = "btnBurtgeh";
            btnBurtgeh.Size = new Size(250, 50);
            btnBurtgeh.TabIndex = 2;
            btnBurtgeh.Text = "Бүртгэх";
            btnBurtgeh.UseVisualStyleBackColor = true;
            btnBurtgeh.Click += btnBurtgeh_Click;
            // 
            // txtNer
            // 
            txtNer.Location = new Point(30, 140);
            txtNer.MaxLength = 30;
            txtNer.Name = "txtNer";
            txtNer.Size = new Size(250, 39);
            txtNer.TabIndex = 1;
            // 
            // txtOwog
            // 
            txtOwog.Location = new Point(30, 60);
            txtOwog.MaxLength = 30;
            txtOwog.Name = "txtOwog";
            txtOwog.Size = new Size(250, 39);
            txtOwog.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 190);
            label3.Name = "label3";
            label3.Size = new Size(197, 32);
            label3.TabIndex = 0;
            label3.Text = "Сонгосон тэмдэг";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 110);
            label2.Name = "label2";
            label2.Size = new Size(56, 32);
            label2.TabIndex = 0;
            label2.Text = "Нэр";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 30);
            label1.Name = "label1";
            label1.Size = new Size(68, 32);
            label1.TabIndex = 0;
            label1.Text = "Овог";
            // 
            // tabStat
            // 
            tabStat.BackColor = Color.White;
            tabStat.Controls.Add(dgvOnisogo);
            tabStat.Controls.Add(dgvHuuhed);
            tabStat.Location = new Point(4, 34);
            tabStat.Name = "tabStat";
            tabStat.Padding = new Padding(3);
            tabStat.Size = new Size(1032, 538);
            tabStat.TabIndex = 1;
            tabStat.Text = "Статистик";
            // 
            // dgvOnisogo
            // 
            dgvOnisogo.AllowUserToAddRows = false;
            dgvOnisogo.AllowUserToDeleteRows = false;
            dgvOnisogo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOnisogo.BackgroundColor = Color.White;
            dgvOnisogo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOnisogo.Dock = DockStyle.Fill;
            dgvOnisogo.Location = new Point(3, 283);
            dgvOnisogo.MultiSelect = false;
            dgvOnisogo.Name = "dgvOnisogo";
            dgvOnisogo.ReadOnly = true;
            dgvOnisogo.RowHeadersVisible = false;
            dgvOnisogo.RowHeadersWidth = 62;
            dgvOnisogo.RowTemplate.Height = 60;
            dgvOnisogo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOnisogo.Size = new Size(1026, 252);
            dgvOnisogo.TabIndex = 1;
            // 
            // dgvHuuhed
            // 
            dgvHuuhed.AllowUserToAddRows = false;
            dgvHuuhed.AllowUserToDeleteRows = false;
            dgvHuuhed.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHuuhed.BackgroundColor = Color.White;
            dgvHuuhed.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHuuhed.Dock = DockStyle.Top;
            dgvHuuhed.Location = new Point(3, 3);
            dgvHuuhed.MultiSelect = false;
            dgvHuuhed.Name = "dgvHuuhed";
            dgvHuuhed.ReadOnly = true;
            dgvHuuhed.RowHeadersVisible = false;
            dgvHuuhed.RowHeadersWidth = 62;
            dgvHuuhed.RowTemplate.Height = 60;
            dgvHuuhed.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHuuhed.Size = new Size(1026, 280);
            dgvHuuhed.TabIndex = 0;
            dgvHuuhed.SelectionChanged += dgvHuuhed_SelectionChanged;
            // 
            // pnlNevtreh
            // 
            pnlNevtreh.Controls.Add(txtNuutsUg);
            pnlNevtreh.Controls.Add(lblNuutsUg);
            pnlNevtreh.Controls.Add(btnNevtreh);
            pnlNevtreh.Controls.Add(txtNevtrehNer);
            pnlNevtreh.Controls.Add(lblNevtrehNer);
            pnlNevtreh.Dock = DockStyle.Fill;
            pnlNevtreh.Location = new Point(0, 0);
            pnlNevtreh.Name = "pnlNevtreh";
            pnlNevtreh.Size = new Size(1040, 576);
            pnlNevtreh.TabIndex = 1;
            // 
            // txtNuutsUg
            // 
            txtNuutsUg.Location = new Point(350, 310);
            txtNuutsUg.Name = "txtNuutsUg";
            txtNuutsUg.Size = new Size(300, 39);
            txtNuutsUg.TabIndex = 4;
            txtNuutsUg.UseSystemPasswordChar = true;
            // 
            // lblNuutsUg
            // 
            lblNuutsUg.AutoSize = true;
            lblNuutsUg.Location = new Point(350, 280);
            lblNuutsUg.Name = "lblNuutsUg";
            lblNuutsUg.Size = new Size(97, 32);
            lblNuutsUg.TabIndex = 3;
            lblNuutsUg.Text = "Нууц үг";
            // 
            // btnNevtreh
            // 
            btnNevtreh.Location = new Point(350, 370);
            btnNevtreh.Name = "btnNevtreh";
            btnNevtreh.Size = new Size(300, 45);
            btnNevtreh.TabIndex = 2;
            btnNevtreh.Text = "Нэвтрэх";
            btnNevtreh.UseVisualStyleBackColor = true;
            btnNevtreh.Click += btnNevtreh_Click;
            // 
            // txtNevtrehNer
            // 
            txtNevtrehNer.Location = new Point(350, 230);
            txtNevtrehNer.Name = "txtNevtrehNer";
            txtNevtrehNer.Size = new Size(300, 39);
            txtNevtrehNer.TabIndex = 1;
            // 
            // lblNevtrehNer
            // 
            lblNevtrehNer.AutoSize = true;
            lblNevtrehNer.Location = new Point(350, 200);
            lblNevtrehNer.Name = "lblNevtrehNer";
            lblNevtrehNer.Size = new Size(147, 32);
            lblNevtrehNer.TabIndex = 0;
            lblNevtrehNer.Text = "Нэвтрэх нэр";
            // 
            // Bagsh
            // 
            AcceptButton = btnNevtreh;
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1040, 576);
            Controls.Add(tabBagsh);
            Controls.Add(pnlNevtreh);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Bagsh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Багшийн хэсэг";
            tabBagsh.ResumeLayout(false);
            tabBurtgel.ResumeLayout(false);
            tabBurtgel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSongoson).EndInit();
            tabStat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOnisogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHuuhed).EndInit();
            pnlNevtreh.ResumeLayout(false);
            pnlNevtreh.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabBagsh;
        private TabPage tabBurtgel;
        private TabPage tabStat;
        private Panel pnlNevtreh;
        private TextBox txtNuutsUg;
        private Label lblNuutsUg;
        private Button btnNevtreh;
        private TextBox txtNevtrehNer;
        private Label lblNevtrehNer;
        private PictureBox picSongoson;
        private Button btnBurtgeh;
        private TextBox txtOwog;
        private Label label1;
        private TextBox txtNer;
        private Label label2;
        private Label label3;
        private FlowLayoutPanel flpSulTemdeg;
        private DataGridView dgvOnisogo;
        private DataGridView dgvHuuhed;
    }
}