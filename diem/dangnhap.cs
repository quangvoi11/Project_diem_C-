using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace diem
{
    public partial class dangnhap: Form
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

        public dangnhap()
        {
            InitializeComponent();
        }

        private void txt_nhaptaikhoan_Enter(object sender, EventArgs e)
        {
            if (txt_nhaptaikhoan.Text == "Nhập tài khoản")
            {
                txt_nhaptaikhoan.Text = "";
                txt_nhaptaikhoan.ForeColor = Color.Black;
            }
        }

        private void txt_nhaptaikhoan_Leave(object sender, EventArgs e)
        {
            if (txt_nhaptaikhoan.Text == "")
            {
                txt_nhaptaikhoan.Text = "Nhập tài khoản";
                txt_nhaptaikhoan.ForeColor = Color.Gray;
            }
        }

        private void txt_nhapmatkhau_Enter(object sender, EventArgs e)
        {
            if (txt_nhapmatkhau.Text == "Nhập mật khẩu")
            {
                txt_nhapmatkhau.Text = "";
                txt_nhapmatkhau.ForeColor = Color.Black;
            }
        }

        private void txt_nhapmatkhau_Leave(object sender, EventArgs e)
        {
            if (txt_nhapmatkhau.Text == "")
            {
                txt_nhapmatkhau.Text = "Nhập mật khẩu";
                txt_nhapmatkhau.ForeColor = Color.Gray;
            }
        }

        private void btn_dangnhap_Click(object sender, EventArgs e)
        {
            string taikhoan = txt_nhaptaikhoan.Text.Trim();
            string matkhau = txt_nhapmatkhau.Text.Trim();
            if (xacthucnguoidung(taikhoan, matkhau))
            {
                if (phiennguoidung.Instance.trangthai != "ACTIVE")
                {
                    MessageBox.Show("Tài khoản đã bị khóa! Hãy liên hệ với giáo viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                trangchu trangchu = new trangchu();
                trangchu.Show();
                this.Hide(); 
            }
            else 
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_huy_Click(object sender, EventArgs e)
        {
            txt_nhaptaikhoan.Text = "Nhập tài khoản";
            txt_nhaptaikhoan.ForeColor = Color.Gray;
            txt_nhapmatkhau.Text = "Nhập mật khẩu";
            txt_nhapmatkhau.ForeColor = Color.Gray;

        }

        private bool xacthucnguoidung(string taikhoan, string matkhau)
        {
            OpenConnection();
            string sql = "SELECT quyen, trangthai FROM taikhoan WHERE taikhoan = @taikhoan AND matkhau = @matkhau";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@taikhoan", taikhoan);
                cmd.Parameters.AddWithValue("@matkhau", matkhau);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string quyen = reader["quyen"].ToString();
                        string trangthai = reader["trangthai"].ToString();

                        phiennguoidung.Instance.SetUser(taikhoan, quyen, trangthai);
                        CloseConnection();
                        return true;
                    }
                }
            }
            CloseConnection();
            return false;
        }
    }
}
