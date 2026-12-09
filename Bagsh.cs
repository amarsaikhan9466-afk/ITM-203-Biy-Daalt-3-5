using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace OnisogoTogloom
{
    public partial class Bagsh : Form
    {
        int bagshId;
        int songosonTemdeg = 0;
        PictureBox songosonPic;

        public Bagsh()
        {
            InitializeComponent();
            pnlNevtreh.BringToFront();
        }

        private void btnNevtreh_Click(object sender, EventArgs e)
        {
            DataTable dt = Db.Procedure("BagshNevtreh",
                new SqlParameter("@NevtrehNer", txtNevtrehNer.Text),
                new SqlParameter("@NuutsUg", txtNuutsUg.Text));

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Нэвтрэх нэр эсвэл нууц үг буруу байна.");
                txtNuutsUg.Clear();
                return;
            }

            bagshId = Convert.ToInt32(dt.Rows[0]["Bagsh_ID"]);
            Text = "Багш: " + dt.Rows[0]["Owog"] + " " + dt.Rows[0]["Ner"];

            Db.ConnStr = Db.BagshConn;      
            pnlNevtreh.Visible = false;

            SulTemdeguudAchaalah();
            StatAchaalah();
        }


        void SulTemdeguudAchaalah()
        {
            flpSulTemdeg.Controls.Clear();
            songosonTemdeg = 0;
            songosonPic = null;
            picSongoson.Image = null;

            DataTable dt = Db.Procedure("SulTemdeguud");
            foreach (DataRow mur in dt.Rows)
            {
                PictureBox pic = new PictureBox();
                pic.Size = new Size(90, 90);
                pic.Padding = new Padding(5);
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                pic.Cursor = Cursors.Hand;
                pic.Image = Db.Zurag(mur["Zurag"]);
                pic.Tag = mur["Temdegt_ID"];
                pic.Click += Temdeg_Click;
                flpSulTemdeg.Controls.Add(pic);
            }
        }

        void Temdeg_Click(object sender, EventArgs e)
        {
            if (songosonPic != null)
                songosonPic.BackColor = Color.Transparent;

            songosonPic = (PictureBox)sender;
            songosonPic.BackColor = Color.LightSkyBlue;
            songosonTemdeg = Convert.ToInt32(songosonPic.Tag);
            picSongoson.Image = songosonPic.Image;
        }

        private void btnBurtgeh_Click(object sender, EventArgs e)
        {
            if (txtOwog.Text.Trim() == "" || txtNer.Text.Trim() == "")
            {
                MessageBox.Show("Овог, нэрээ бөглөнө үү.");
                return;
            }
            if (songosonTemdeg == 0)
            {
                MessageBox.Show("Тэмдэг сонгоно уу.");
                return;
            }

            DataTable dt = Db.Procedure("HuuhedBurtgeh",
                new SqlParameter("@Owog", txtOwog.Text.Trim()),
                new SqlParameter("@Ner", txtNer.Text.Trim()),
                new SqlParameter("@Temdegt_ID", songosonTemdeg),
                new SqlParameter("@Bagsh_ID", bagshId));

            int huuhedId = Convert.ToInt32(dt.Rows[0]["Huuhed_ID"]);
            if (huuhedId == -1)
            {
                MessageBox.Show("Энэ тэмдэг өөр хүүхдэд олгогдсон байна.");
            }
            else
            {
                MessageBox.Show(txtNer.Text + " бүртгэгдлээ.");
                txtOwog.Clear();
                txtNer.Clear();
            }

            SulTemdeguudAchaalah();
            StatAchaalah();
        }

        void StatAchaalah()
        {
            dgvHuuhed.DataSource = Db.Procedure("StatHuuhed");
            dgvHuuhed.Columns["Huuhed_ID"].Visible = false;
            ((DataGridViewImageColumn)dgvHuuhed.Columns["Тэмдэг"]).ImageLayout =
                DataGridViewImageCellLayout.Zoom;
        }

        private void dgvHuuhed_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHuuhed.CurrentRow == null) return;

            int huuhedId = Convert.ToInt32(dgvHuuhed.CurrentRow.Cells["Huuhed_ID"].Value);
            dgvOnisogo.DataSource = Db.Procedure("StatHuuhedOnisogo",
                new SqlParameter("@Huuhed_ID", huuhedId));
            ((DataGridViewImageColumn)dgvOnisogo.Columns["Хариу"]).ImageLayout =
                DataGridViewImageCellLayout.Zoom;
        }
    }
}