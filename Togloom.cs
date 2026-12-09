using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace OnisogoTogloom
{
    public partial class Togloom : Form
    {
        int huuhedId;            
        int togloltId;           
        int hariultId;          
        int dugaar;              
        object onisogoDuu;      
        object sejuurDuu;       
        bool sejuurAshiglasan;  

        PictureBox[] songoltuud; 
        Button[] nerTovch;       
        PictureBox[] odnuud;     

        public Togloom(int huuhedId, Image temdeg)
        {
            InitializeComponent();
            this.huuhedId = huuhedId;
            picTemdeg.Image = temdeg;      

            songoltuud = new PictureBox[] { picHariu1, picHariu2, picHariu3 };
            nerTovch = new Button[] { btnNer1, btnNer2, btnNer3 };
            odnuud = new PictureBox[] { picOd1, picOd2, picOd3, picOd4, picOd5 };
        }

      
        void TogloltEhluuleh()
        {
            DataTable dt = Db.Procedure("TogloltEhluuleh",
                new SqlParameter("@Huuhed_ID", huuhedId));
            togloltId = Convert.ToInt32(dt.Rows[0]["Toglolt_ID"]);

            foreach (PictureBox p in odnuud)
                p.Image = Properties.Resources.od_saaral;

            DaraagiinOnisogo();
        }

        void DaraagiinOnisogo()
        {
            DataTable dt = Db.Procedure("DaraagiinOnisogo",
                new SqlParameter("@Toglolt_ID", togloltId));

            if (dt.Rows.Count == 0)      
            {
                TogloltDuusah();
                return;
            }

            DataRow mur = dt.Rows[0];
            hariultId = Convert.ToInt32(mur["Hariult_ID"]);
            dugaar = Convert.ToInt32(mur["Dugaar"]);
            onisogoDuu = mur["Duu"];
            sejuurDuu = mur["SejuurDuu"];
            sejuurAshiglasan = false;

            DataTable zurguud = Db.Procedure("HariuSongoltuud",
                new SqlParameter("@Onisogo_ID", mur["Onisogo_ID"]));

            for (int i = 0; i < 3; i++)
            {
                songoltuud[i].Image = Db.Zurag(zurguud.Rows[i]["Zurag"]);
                songoltuud[i].Tag = zurguud.Rows[i]["Zurag_ID"];   
                songoltuud[i].BackColor = Color.Transparent;      
                songoltuud[i].Enabled = true;
                nerTovch[i].Tag = zurguud.Rows[i]["Duu"];         
            }
        }

        private void btnSonsoh_Click(object sender, EventArgs e)
        {
            Db.Duu(onisogoDuu);
        }

        private void btnSejuur_Click(object sender, EventArgs e)
        {
            sejuurAshiglasan = true;
            Db.Duu(sejuurDuu);
        }

        private void Ner_Click(object sender, EventArgs e)
        {
            Button tovch = (Button)sender;
            Db.Duu(tovch.Tag);
        }

        private async void Songolt_Click(object sender, EventArgs e)
        {
            PictureBox pic = (PictureBox)sender;
            foreach (PictureBox p in songoltuud) p.Enabled = false;   

            DataTable dt = Db.Procedure("HariultShalgah",
                new SqlParameter("@Hariult_ID", hariultId),
                new SqlParameter("@SongosonZurag", pic.Tag),
                new SqlParameter("@SejuurAshiglasan", sejuurAshiglasan));
            DataRow mur = dt.Rows[0];

            bool zuv = Convert.ToBoolean(mur["ZuwBuruu"]);
            int zuvZuragId = Convert.ToInt32(mur["ZuwZurag_ID"]);

            if (zuv)
            {
                pic.BackColor = Color.LightGreen;                          
                odnuud[dugaar - 1].Image = Properties.Resources.od_shar;   
            }
            else
            {
                pic.BackColor = Color.LightCoral;                          
                foreach (PictureBox p in songoltuud)                       
                    if (Convert.ToInt32(p.Tag) == zuvZuragId)
                    p.BackColor = Color.LightGreen;
                Db.Duu(mur["ZuwDuu"]);                                      
            }

            await Task.Delay(2500);      
            if (IsDisposed) return;
            DaraagiinOnisogo();          
        }

        void TogloltDuusah()
        {
            DataTable dt = Db.Procedure("TogloltDun",
                new SqlParameter("@Toglolt_ID", togloltId));
            int od = Convert.ToInt32(dt.Rows[0]["Od"]);

            Dun dun = new Dun(od);
            if (dun.ShowDialog() == DialogResult.Retry)   
                TogloltEhluuleh();                        
            else                                          
                Close();                                  
        }

        private void btnGarah_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnButsah_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnEhleh_Click(object sender, EventArgs e)
        {
            pnlEhleh.Visible = false;
            TogloltEhluuleh();
        }
    }
}