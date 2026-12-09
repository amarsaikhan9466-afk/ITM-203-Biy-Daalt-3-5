using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Media;
using Microsoft.Data.SqlClient;

namespace OnisogoTogloom
{
    public static class Db
    {
        public static string HuuhedConn =
            "Data Source=DESKTOP-LQU1IL0;Initial Catalog=BiyDaalt;User ID=OnisogoApp;Password=Onisogo123;Trust Server Certificate=True";

        public static string BagshConn =
            "Data Source=DESKTOP-LQU1IL0;Initial Catalog=BiyDaalt;User ID=BagshUser;Password=Bagsh123;Trust Server Certificate=True";

        public static string ConnStr = HuuhedConn;

        public static DataTable Procedure(string ner, params SqlParameter[] parametruud)
        {
            SqlConnection con = new SqlConnection(ConnStr);
            SqlCommand cmd = new SqlCommand(ner, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddRange(parametruud);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        public static Image Zurag(object utga)
        {
            byte[] bytes = (byte[])utga;
            return Image.FromStream(new MemoryStream(bytes));
        }

        static SoundPlayer toglogch;
        public static void Duu(object utga)
        {
            if (utga == DBNull.Value) return;
            byte[] bytes = (byte[])utga;
            toglogch?.Stop();
            toglogch = new SoundPlayer(new MemoryStream(bytes));
            toglogch.Play();
        }
    }
}