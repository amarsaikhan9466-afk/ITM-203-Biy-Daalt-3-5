using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OnisogoTogloom
{
    public partial class Dun : Form
    {
        public Dun(int odToo)
        {
            InitializeComponent();
            PictureBox[] od = { picDun1, picDun2, picDun3, picDun4, picDun5 };

            for (int i = 0; i < 5; i++)
            {
                if (i < odToo)
                    od[i].Image = Properties.Resources.od_shar;
                else
                    od[i].Image = Properties.Resources.od_saaral;
            }
        }
    }
}
