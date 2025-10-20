using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace diem.giang
{
    public partial class hoso: UserControl
    {
        SqlConnection con = quanlydiem.con;

        private void OpenConnection()
        {
            if (con.State == ConnectionState.Closed) con.Open();
        }

        private void CloseConnection()
        {
            if (con.State == ConnectionState.Open) con.Close();
        }

        public hoso()
        {
            InitializeComponent();
            label2.Text = "Tên tài khoản: " + phiennguoidung.Instance.taikhoan;
            label3.Text = "Xin chào " + phiennguoidung.Instance.taikhoan + "\nBạn đang là: " + phiennguoidung.Instance.quyen;
            load_gioithieu();
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            string gioithieu = this.textBox1.Text;
            string taikhoan = phiennguoidung.Instance.taikhoan;
            OpenConnection();
            string sql = "UPDATE taikhoan SET gioithieu = @gioithieu WHERE taikhoan = @taikhoan";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@gioithieu", gioithieu);
            cmd.Parameters.AddWithValue("@taikhoan", taikhoan);
            cmd.ExecuteNonQuery();
            CloseConnection();
            load_gioithieu();
        }

        public void load_gioithieu() {
            string taikhoan = phiennguoidung.Instance.taikhoan;
            OpenConnection();
            string sql = "SELECT gioithieu FROM taikhoan WHERE taikhoan = @taikhoan";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@taikhoan", taikhoan);

            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                textBox1.Text = reader["gioithieu"].ToString();
            }
            reader.Close();
            CloseConnection();
        }
    }
}
