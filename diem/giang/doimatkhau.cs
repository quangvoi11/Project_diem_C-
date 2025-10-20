using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using System.Data.SqlClient;

namespace diem.giang
{
    public partial class doimatkhau: UserControl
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

        public doimatkhau()
        {
            InitializeComponent();
            txt_taikhoan.Text = phiennguoidung.Instance.taikhoan;
        }

        private void doiMatKhau(string taikhoan, string matkhauMoi)
        {
            OpenConnection();
            string sql = "UPDATE taikhoan SET matkhau = @matkhauMoi WHERE taikhoan = @taikhoan";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@taikhoan", taikhoan);
                cmd.Parameters.AddWithValue("@matkhauMoi", matkhauMoi); 

                int rowsAffected = cmd.ExecuteNonQuery();
                CloseConnection();

                if (rowsAffected > 0)
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Có lỗi xảy ra, vui lòng thử lại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btn_doi_Click(object sender, EventArgs e)
        {
            if (txt_matkhaumoi.Text != txt_nhaplai.Text) {
                MessageBox.Show("Yêu cầu nhập lại đúng mật khẩu mới!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            doiMatKhau(txt_taikhoan.Text, txt_matkhaumoi.Text);
        }

        private void btn_trang_Click(object sender, EventArgs e)
        {
            txt_matkhaucu.Text = "";
            txt_matkhaumoi.Text = "";
            txt_nhaplai.Text = "";
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
