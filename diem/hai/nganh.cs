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
    public partial class nganh : UserControl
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
        public nganh()
        {
            InitializeComponent();
            load_table();
            LoadMakhoa();
        }

        public bool check_trungmanganh(string manganh)
        {
            //connect
            OpenConnection();
            //command
            String sql = "select count(*) from nganh where manganh = @manganh";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@manganh", manganh);
            int count = (int)cmd.ExecuteScalar();
            //closeconnect
            CloseConnection();
            //check
            if (count > 0)
            {
                MessageBox.Show("Mã ngành đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }

        public void load_table()
        {
            //connect
            OpenConnection();
            //command 
            string sql = @"
        SELECT ng.manganh, ng.tennganh, ng.makhoa, 
               k.tenkhoa
        FROM nganh ng 
        JOIN khoa k ON ng.makhoa = k.makhoa";

            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();


            dataGrvnganh.DataSource = tb;
            dataGrvnganh.Refresh();

        }


        private void LoadMakhoa()
        {
            OpenConnection();
            // tao doi tuong conmand

            String sql = "Select * from khoa";
            SqlCommand cmd = new SqlCommand(sql, con);

            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            // tao dt dataTbalse lat dl tu da
            DataTable tb = new DataTable();
            da.Fill(tb);

            CloseConnection();

            DataRow r = tb.NewRow();
            r["makhoa"] = "1";
            r["tenkhoa"] = "---Tên khoa---";
            tb.Rows.InsertAt(r, 0);
            //do dl tb vao cbx
            cbxmakhoa.DataSource = tb;
            cbxmakhoa.DisplayMember = "tenkhoa";
            cbxmakhoa.ValueMember = "makhoa";

           

        }
        private void btn_them_Click(object sender, EventArgs e)
        {
            String manganh = txt_manganh.Text.Trim();
            String tennganh = txt_tennganh.Text.Trim();
            String makhoa = cbxmakhoa.SelectedValue.ToString() ?? "";

            if (string.IsNullOrEmpty(manganh) ||
                string.IsNullOrEmpty(tennganh) ||
                string.IsNullOrEmpty(makhoa))

            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (check_trungmanganh(manganh))
            {
                txt_manganh.Focus();
                return;
            }
            //connect
            OpenConnection();
            //command
            string sql = "Insert into nganh values (@manganh, @tenkhoa, @makhoa)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@manganh", manganh);
            cmd.Parameters.AddWithValue("@tenkhoa", tennganh);
            cmd.Parameters.AddWithValue("@makhoa", makhoa);
            cmd.ExecuteNonQuery();
            //closecon
            CloseConnection();
            //messbox
            MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            load_table();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (dataGrvnganh.SelectedRows.Count > 0)
            {
                string manganh = txt_manganh.Text.Trim();
                string tennganh = txt_tennganh.Text.Trim();
                string makhoa = cbxmakhoa.SelectedValue.ToString();
                if (string.IsNullOrEmpty(manganh) ||
                    string.IsNullOrEmpty(tennganh)||
                    string.IsNullOrEmpty(makhoa))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //connect
                OpenConnection();
                //command
                string sql = "Update nganh set tennganh = @tennganh , makhoa = @makhoa where manganh = @manganh";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@manganh", manganh);
                cmd.Parameters.AddWithValue("@tennganh", tennganh);
                cmd.Parameters.AddWithValue("@makhoa", makhoa);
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
            if (dataGrvnganh.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string manganh = dataGrvnganh.SelectedRows[0].Cells["manganh"].Value.ToString();
                    //connect
                    OpenConnection();
                    //command
                    string sql = "delete from nganh where manganh = @manganh";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@manganh", manganh);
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
            txt_manganh.Text = "";
            txt_tennganh.Text = "";
            cbxmakhoa.SelectedIndex = 0;


        }
        
       
        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            String tk = txt_timkiem.Text.Trim();
            String tk2 = txt_timkiem2.Text.Trim();

            OpenConnection();
            String sql = "Select * from nganh Where manganh Like'%" + tk + "%' and tennganh Like N'%" + tk2 + "%'";
            SqlCommand cmd = new SqlCommand(sql, con);
            // tao dt data

            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;

            DataTable tb = new DataTable();
            da.Fill(tb);

            CloseConnection();
            //datagridview
            dataGrvnganh.DataSource = tb;
            dataGrvnganh.Refresh();
        }

        private void dataGrvnganh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
            if (e.RowIndex >= 0 && e.RowIndex < dataGrvnganh.Rows.Count)
            {
                int i = e.RowIndex;

                txt_manganh.Text = dataGrvnganh.Rows[i].Cells[0].Value?.ToString() ?? "";
                txt_tennganh.Text = dataGrvnganh.Rows[i].Cells[1].Value?.ToString() ?? "";
                cbxmakhoa.SelectedValue = dataGrvnganh.Rows[i].Cells[2].Value ?? "";
                cbxmakhoa.Text = dataGrvnganh.Rows[i].Cells[3].Value?.ToString() ?? "";
            }
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắn chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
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
    }
}
