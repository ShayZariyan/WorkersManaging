using System;
using System.Data;
using System.Data.SqlClient;

namespace DATA
{
    public class DbContext
    {
        public string ConnStr { get; set; }
        public SqlConnection Conn { get; set; }

        public DbContext()
        {
            try
            {
                ConnStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Shayz\Documents\WorkersM.mdf;Integrated Security=True;Connect Timeout=30;";
                Conn = new SqlConnection(ConnStr);
                Conn.Open();
            }
            catch (Exception ex)
            {
                throw new Exception("❌ שגיאה בפתיחת החיבור למסד הנתונים: " + ex.Message);
            }
        }

        public void Close()
        {
            if (Conn != null && Conn.State == ConnectionState.Open)
                Conn.Close();
        }

        public int ExecuteNonQuery(string sql)
        {
            if (Conn != null && Conn.State != ConnectionState.Open)
                Conn.Open();

            using (SqlCommand cmd = new SqlCommand(sql, Conn))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        public DataTable Execute(string sql)
        {
            if (Conn != null && Conn.State != ConnectionState.Open)
                Conn.Open();

            using (SqlCommand cmd = new SqlCommand(sql, Conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public object ExecuteScalar(string sql)
        {
            if (Conn != null && Conn.State != ConnectionState.Open)
                Conn.Open();

            using (SqlCommand cmd = new SqlCommand(sql, Conn))
            {
                return cmd.ExecuteScalar();
            }
        }
    }
}
