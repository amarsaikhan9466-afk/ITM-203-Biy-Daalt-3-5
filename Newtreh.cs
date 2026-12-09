using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace OnisogoTogloom
{
    public partial class Newtreh : Form
    {
        const int TemdegHemjee = 180;   
        const int Zai = 20;         

        public Newtreh()
        {
            InitializeComponent();
            this.Controls.Add(btnBagsh);
            btnBagsh.Anchor = AnchorStyles.Top | AnchorStyles.Left;   
            btnBagsh.Location = new Point(10, 10);
            btnBagsh.BringToFront();
        }
        private void NevtrehForm_Load(object sender, EventArgs e)
        {
            TemdeguudAchaalah();
        }

        private void TemdeguudAchaalah()
        {
            flpTemdeg.Controls.Clear();
            DataTable dt = Db.Procedure("NevtrehTemdeguud");

            foreach (DataRow mur in dt.Rows)
            {
                PictureBox pic = new PictureBox();
                pic.Size = new Size(TemdegHemjee + 20, TemdegHemjee + 20);
                pic.Margin = new Padding(Zai - 10);
                pic.Padding = new Padding(10);
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                pic.BackColor = Color.Transparent;
                pic.Cursor = Cursors.Hand;
                pic.Image = Db.Zurag(mur["Zurag"]);
                pic.Tag = mur["Huuhed_ID"];

                pic.Click += Temdeg_Click;
                pic.MouseEnter += Temdeg_MouseEnter;
                pic.MouseLeave += Temdeg_MouseLeave;
                flpTemdeg.Controls.Add(pic);
                if (flpTemdeg.Controls.Count % 5 == 0)
                    flpTemdeg.SetFlowBreak(pic, true);

            }
            Golluulah();
        }

    
        private void Golluulah()
        {
            int neg = TemdegHemjee + Zai * 2;
            int too = flpTemdeg.Controls.Count;
            if (too == 0) return;

            int murondToo = Math.Min(too, 5);
            int murToo = (too + murondToo - 1) / murondToo;

            int zuun = (flpTemdeg.ClientSize.Width - murondToo * neg) / 2;
            int deed = Math.Max(20, (flpTemdeg.ClientSize.Height - murToo * neg) / 2);
            flpTemdeg.Padding = new Padding(zuun, deed, 0, 0);
        }

        private void NevtrehForm_Resize(object sender, EventArgs e)
        {
            Golluulah();
        }

        private void Temdeg_MouseEnter(object sender, EventArgs e)
        {
            PictureBox pic = (PictureBox)sender;
            pic.Padding = new Padding(0);
        }

        private void Temdeg_MouseLeave(object sender, EventArgs e)
        {
            PictureBox pic = (PictureBox)sender;
            pic.Padding = new Padding(10);
        }

        private void Temdeg_Click(object sender, EventArgs e)
        {
            PictureBox pic = (PictureBox)sender;
            int huuhedId = Convert.ToInt32(pic.Tag);

            Togloom f = new Togloom(huuhedId, pic.Image);
            f.FormClosed += (s, a) => this.Show();   
            this.Hide();
            f.Show();
        }

        private void btnBagsh_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Багшийн цонх");          
        }

        private void btnBagsh_Click_1(object sender, EventArgs e)
        {
            Bagsh f = new Bagsh();          
            f.ShowDialog();                 
            Db.ConnStr = Db.HuuhedConn;     
            TemdeguudAchaalah();
        }
    }
}
