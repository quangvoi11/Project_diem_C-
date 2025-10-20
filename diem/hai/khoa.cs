using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace diem.hai
{
    public partial class khoa : UserControl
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
        public khoa()
        {
            InitializeComponent();
            load_table();
        }
        public bool check_trungmakhoa(string makhoa)
        {
            //connect
            OpenConnection();
            //command
            String sql = "select count(*) from khoa where makhoa = @makhoa";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@makhoa", makhoa);
            int count = (int)cmd.ExecuteScalar();
            //closeconnect
            CloseConnection();
            //check
            if (count > 0)
            {
                MessageBox.Show("Mã khoa đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }

        public void load_table()
        {
            //connect
            OpenConnection();
            //command 
            String sql = "Select * from khoa";

            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();


            dataGrvkhoa.DataSource = tb;
            dataGrvkhoa.Refresh();


        }



        private void btn_them_Click(object sender, EventArgs e)
        {
            string makhoa = txt_makhoa.Text.Trim();
            string tenkhoa = txt_tenkhoa.Text.Trim();

            if (string.IsNullOrEmpty(makhoa) ||
                string.IsNullOrEmpty(tenkhoa))

            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (check_trungmakhoa(makhoa))
            {
                txt_makhoa.Focus();
                return;
            }
            //connect
            OpenConnection();
            //command
            string sql = "insert into khoa values (@makhoa, @tenkhoa)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@makhoa", makhoa);
            cmd.Parameters.AddWithValue("@tenkhoa", tenkhoa);

            cmd.ExecuteNonQuery();
            //closecon
            CloseConnection();
            //messbox
            MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            load_table();
        }

        private void txt_timkiem_Enter(object sender, EventArgs e)
        {
            if (txt_timkiem.Text == "Nhập mã")
            {
                txt_timkiem.Text = "";
                txt_timkiem.ForeColor = Color.Black;
            }
        }

        private void txt_timkiem_Leave(object sender, EventArgs e)
        {
            if (txt_timkiem.Text == "")
            {
                txt_timkiem.Text = "Nhập mã";
                txt_timkiem.ForeColor = Color.Gray;
            }
        }

        private void txt_timkiem2_Enter(object sender, EventArgs e)
        {
            if (txt_timkiem2.Text == "Nhập tên")
            {
                txt_timkiem2.Text = "";
                txt_timkiem2.ForeColor = Color.Black;
            }
        }

        private void txt_timkiem2_Leave(object sender, EventArgs e)
        {
            if (txt_timkiem2.Text == "")
            {
                txt_timkiem2.Text = "Nhập tên";
                txt_timkiem2.ForeColor = Color.Gray;
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (dataGrvkhoa.SelectedRows.Count > 0)
            {
                string makhoa = txt_makhoa.Text.Trim();
                string tenkhoa = txt_tenkhoa.Text.Trim();

                if (string.IsNullOrEmpty(makhoa) ||
                    string.IsNullOrEmpty(tenkhoa))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //connect
                OpenConnection();
                //command
                string sql = "Update khoa set tenkhoa = @tenkhoa where makhoa = @makhoa";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@makhoa", makhoa);
                cmd.Parameters.AddWithValue("@tenkhoa", tenkhoa);

                cmd.ExecuteNonQuery();
                //closecon
                CloseConnection();
                //messbox
                MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load_table();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (dataGrvkhoa.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string makhoa = dataGrvkhoa.SelectedRows[0].Cells["makhoa"].Value.ToString();
                    //connect
                    OpenConnection();
                    //command
                    string sql = "delete from khoa where makhoa = @makhoa";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@makhoa", makhoa);
                    cmd.ExecuteNonQuery();
                    //closeconnect
                    CloseConnection();
                    //mess
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    load_table();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_trang_Click(object sender, EventArgs e)
        {
            txt_makhoa.Focus();
            txt_makhoa.Enabled = true;
            txt_makhoa.Text = "";
            txt_tenkhoa.Text = "";

        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắn chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            string tk = txt_timkiem.Text.Trim();
            string tk2 = txt_timkiem2.Text.Trim();
            //connect
            OpenConnection();
            //command
            string sql = "SELECT * FROM khoa WHERE makhoa LIKE @tk AND tenkhoa LIKE @tk2";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@tk", "%" + tk + "%");
            cmd.Parameters.AddWithValue("@tk2", "%" + tk2 + "%");

           
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;

            DataTable tb = new DataTable();
            da.Fill(tb);
           
            CloseConnection();
            //datagridview
            dataGrvkhoa.DataSource = tb;
            dataGrvkhoa.Refresh();
        }

        private void dataGrvkhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0) txt_makhoa.Enabled = false;
            txt_makhoa.Text = dataGrvkhoa.Rows[i].Cells[0].Value.ToString();
            txt_tenkhoa.Text = dataGrvkhoa.Rows[i].Cells[1].Value.ToString();

        }
    }
}
