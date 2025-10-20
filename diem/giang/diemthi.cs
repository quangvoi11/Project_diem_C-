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
    public partial class diemthi: UserControl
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

        public diemthi()
        {
            InitializeComponent();
            load_comboBox_lop_tk();
            load_comboBox_lop();
            load_comboBox_hocky();
            load_comboBox_monhoc();
            load_comboBox_sinhvien();
            load_table();
        }

        public void load_comboBox_lop_tk()
        {
            //connect
            OpenConnection();
            //command 
            string sql = "select * from lop";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();
            //defaul one
            DataRow r = tb.NewRow();
            r["malop"] = DBNull.Value;
            r["tenlop"] = "---Lớp---";
            tb.Rows.InsertAt(r, 0);
            //comboBox
            cbo_lop_tk.DataSource = tb;
            cbo_lop_tk.ValueMember = "malop";
            cbo_lop_tk.DisplayMember = "tenlop";
        }

        public void load_comboBox_lop()
        {
            //connect
            OpenConnection();
            //command 
            string sql = "select * from lop";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();
            //defaul one
            DataRow r = tb.NewRow();
            r["malop"] = DBNull.Value;
            r["tenlop"] = "---Lớp---";
            tb.Rows.InsertAt(r, 0);
            //comboBox
            cbo_lop.DataSource = tb;
            cbo_lop.ValueMember = "malop";
            cbo_lop.DisplayMember = "tenlop";
        }

        public void load_comboBox_hocky()
        {
            //connect
            OpenConnection();
            //command 
            string sql = "select * from hocky";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();
            //defaul one
            DataRow r = tb.NewRow();
            r["mahocky"] = DBNull.Value;
            r["tenhocky"] = "---Học kỳ---";
            tb.Rows.InsertAt(r, 0);
            //comboBox
            cbo_hocky.DataSource = tb;
            cbo_hocky.ValueMember = "mahocky";
            cbo_hocky.DisplayMember = "tenhocky";
        }

        public void load_comboBox_sinhvien()
        {
            //connect
            OpenConnection();
            //command
            string sql = "select * from sinhvien";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();

            // Tạo DataTable mới (chuyển masinhvien thành string)
            DataTable tbNew = new DataTable();
            tbNew.Columns.Add("masinhvien", typeof(string));
            tbNew.Columns.Add("hoten", typeof(string));

            // Thêm dòng "---Mã SV---"
            tbNew.Rows.Add("---Mã SV---", "");
            foreach (DataRow row in tb.Rows)
            {
                tbNew.Rows.Add(row["masinhvien"].ToString(), row["hoten"].ToString());
            }

            // Gán vào ComboBox
            cbo_sinhvien.DataSource = tbNew;
            cbo_sinhvien.DisplayMember = "masinhvien";
            cbo_sinhvien.ValueMember = "hoten";
            cbo_sinhvien.SelectedIndex = 0;
        }

        public void load_comboBox_monhoc()
        {
            //connect
            OpenConnection();
            //command 
            string sql = "select * from monhoc";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();
            //defaul one
            DataRow r = tb.NewRow();
            r["mamonhoc"] = DBNull.Value;
            r["tenmonhoc"] = "---Môn học---";
            tb.Rows.InsertAt(r, 0);
            //comboBox
            cbo_monhoc.DataSource = tb;
            cbo_monhoc.ValueMember = "mamonhoc";
            cbo_monhoc.DisplayMember = "tenmonhoc";
        }

        public void load_table()
        {
            //connect
            OpenConnection();
            //command 
            String sql = "SELECT " +
             "    l.tenlop, " +
             "    bd.mahocky, " +
             "    hk.tenhocky, " +
             "    bd.masinhvien, " +
             "    sv.hoten, " +
             "    bd.mamonhoc, " +
             "    mh.tenmonhoc, " +
             "    tc.sotinchi, " +
             "    bd.diemketthuc, " +
             "    bd.diemtongket, " +
             "    bd.diemchu " +
             "FROM bangdiem bd " +
             "JOIN sinhvien sv ON bd.masinhvien = sv.masinhvien " +
             "JOIN lop l ON sv.malop = l.malop " +
             "JOIN hocky hk ON bd.mahocky = hk.mahocky " +
             "JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc " +
             "JOIN tinchi tc ON  mh.matinchi = tc.matinchi " +
             "WHERE bd.lanthi = 1 " +
             "ORDER BY sv.hoten;";

            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();

            // Thêm cột STT vào DataTable (nếu chưa có)
            if (!tb.Columns.Contains("STT"))
            {
                tb.Columns.Add("STT", typeof(int));
            }

            // Gán số thứ tự vào DataTable
            for (int i = 0; i < tb.Rows.Count; i++)
            {
                tb.Rows[i]["STT"] = i + 1;
            }

            // Gán DataTable vào DataGridView
            dataGridView1.DataSource = tb;
            dataGridView1.Refresh();
        }

        private void cbo_lop_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocSinhVien();
            ////var
            //string malop = (cbo_lop.SelectedValue is DataRowView drv) ? drv["malop"].ToString() : cbo_lop.SelectedValue?.ToString();
            ////connect
            //OpenConnection();
            ////command
            //string sql = "SELECT * FROM sinhvien";
            //if (!string.IsNullOrEmpty(malop))
            //{
            //    sql += " WHERE malop = @malop";
            //}
            //SqlCommand cmd = new SqlCommand(sql, con);
            //if (!string.IsNullOrEmpty(malop))
            //{
            //    cmd.Parameters.AddWithValue("@malop", malop);
            //}
            ////adapter
            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            ////table
            //DataTable tb = new DataTable();
            //da.Fill(tb);
            ////closecon
            //CloseConnection();

            //// Tạo DataTable mới (chuyển masinhvien thành string)
            //DataTable tbNew = new DataTable();
            //tbNew.Columns.Add("masinhvien", typeof(string));
            //tbNew.Columns.Add("hoten", typeof(string));

            //// Thêm dòng "---Mã SV---"
            //tbNew.Rows.Add("---Mã SV---", "");
            //foreach (DataRow row in tb.Rows)
            //{
            //    tbNew.Rows.Add(row["masinhvien"].ToString(), row["hoten"].ToString());
            //}

            //// Gán vào ComboBox
            //cbo_sinhvien.DataSource = tbNew;
            //cbo_sinhvien.DisplayMember = "masinhvien";
            //cbo_sinhvien.ValueMember = "hoten";
            //cbo_sinhvien.SelectedIndex = 0;

        }

        private void cbo_sinhvien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo_sinhvien.SelectedIndex < 1 || cbo_sinhvien.SelectedValue == null)
            {
                txt_hoten.Text = "";
            }
            else txt_hoten.Text = cbo_sinhvien.SelectedValue.ToString();
            //if (cbo_sinhvien.SelectedIndex < 1 || cbo_sinhvien.SelectedValue == null)
            //{
            //    txt_hoten.Text = "";
            //    load_comboBox_monhoc();
            //    return;
            //}
            //txt_hoten.Text = cbo_sinhvien.SelectedValue.ToString();
            //string masinhvien = cbo_sinhvien.Text;
            ////connect
            //OpenConnection();
            ////command 
            //string sql = @"
            //    SELECT mh.mamonhoc, mh.tenmonhoc
            //    FROM monhoc mh
            //    WHERE mh.mamonhoc IN (
            //        SELECT d.mamonhoc
            //        FROM bangdiem d
            //        WHERE d.masinhvien = @masinhvien AND d.diemketthuc IS NULL
            //    )";
            //SqlCommand cmd = new SqlCommand(sql, con);
            //cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
            ////adapter
            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            ////table
            //DataTable tb = new DataTable();
            //da.Fill(tb);
            ////closecon
            //CloseConnection();
            ////defaul one
            //DataRow r = tb.NewRow();
            //r["mamonhoc"] = DBNull.Value;
            //r["tenmonhoc"] = "---Môn học---";
            //tb.Rows.InsertAt(r, 0);
            ////comboBox
            //cbo_monhoc.DataSource = tb;
            //cbo_monhoc.ValueMember = "mamonhoc";
            //cbo_monhoc.DisplayMember = "tenmonhoc";
        }

        private void txt_diemketthuc_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Cho phép số, dấu chấm và phím điều khiển
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            // Chỉ cho phép một dấu chấm (.)
            if (e.KeyChar == '.' && txt.Text.Contains("."))
            {
                e.Handled = true;
                return;
            }

            // Kiểm tra giá trị sau khi nhập
            string newText = txt.Text.Insert(txt.SelectionStart, e.KeyChar.ToString());

            if (double.TryParse(newText, out double value))
            {
                if (value > 10.00)
                {
                    e.Handled = true;
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                cbo_lop.Enabled = false;
                cbo_hocky.Enabled = false;
                cbo_sinhvien.Enabled = false;
                cbo_monhoc.Enabled = false;
            }

            cbo_lop.Text = dataGridView1.Rows[i].Cells["tenlop"].Value.ToString();
            cbo_hocky.Text = dataGridView1.Rows[i].Cells["tenhocky"].Value.ToString();
            cbo_sinhvien.Text = dataGridView1.Rows[i].Cells["masinhvien"].Value.ToString();
            cbo_monhoc.Text = dataGridView1.Rows[i].Cells["tenmonhoc"].Value.ToString();

            txt_diemketthuc.Text = dataGridView1.Rows[i].Cells["diemketthuc"].Value.ToString();

            txt_hoten.Text = dataGridView1.Rows[i].Cells["hoten"].Value.ToString();

        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            //var
            string masinhvien = cbo_sinhvien.Text;
            string mahocky = cbo_hocky.SelectedValue?.ToString();
            string mamonhoc = cbo_monhoc.SelectedValue?.ToString();
            string diemketthuc = txt_diemketthuc.Text;
            if (string.IsNullOrEmpty(masinhvien) ||
                string.IsNullOrEmpty(mahocky) ||
                string.IsNullOrEmpty(mamonhoc) ||
                string.IsNullOrEmpty(diemketthuc))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tensinhvien = cbo_sinhvien.SelectedValue?.ToString();
            string tenhocky = cbo_hocky.Text;
            string tenmonhoc = cbo_monhoc.Text;
            //connect
            OpenConnection();
            // Kiểm tra sinh viên đã có điểm môn học trong học kỳ chưa
            string checkSql = "SELECT COUNT(*) FROM bangdiem WHERE masinhvien = @masinhvien AND mamonhoc = @mamonhoc AND mahocky = @mahocky";
            SqlCommand checkCmd = new SqlCommand(checkSql, con);
            checkCmd.Parameters.AddWithValue("@masinhvien", masinhvien);
            checkCmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
            checkCmd.Parameters.AddWithValue("@mahocky", mahocky);

            int count = (int)checkCmd.ExecuteScalar();

            if (count == 0)
            {
                MessageBox.Show("Yêu cầu nhập đúng học kỳ và môn học của sinh viên " + tensinhvien, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CloseConnection();
                return;
            }
            //command
            string sql = "update bangdiem set diemketthuc = @diemketthuc where masinhvien = @masinhvien and mamonhoc = @mamonhoc";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@diemketthuc", diemketthuc);
            cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
            cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
            cmd.ExecuteNonQuery();
            //closecon
            CloseConnection();
            //messbox
            MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            load_table();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                //var
                string masinhvien = cbo_sinhvien.Text;
                string mahocky = cbo_hocky.SelectedValue?.ToString();
                string mamonhoc = cbo_monhoc.SelectedValue?.ToString();
                string diemketthuc = txt_diemketthuc.Text;
                if (string.IsNullOrEmpty(masinhvien) ||
                    string.IsNullOrEmpty(mahocky) ||
                    string.IsNullOrEmpty(mamonhoc) ||
                    string.IsNullOrEmpty(diemketthuc))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //connect
                OpenConnection();
                //command
                string sql = "update bangdiem set diemketthuc = @diemketthuc where masinhvien = @masinhvien and mamonhoc = @mamonhoc";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@diemketthuc", diemketthuc);
                cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
                cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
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
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string masinhvien = dataGridView1.SelectedRows[0].Cells["masinhvien"].Value.ToString();
                    string mamonhoc = dataGridView1.SelectedRows[0].Cells["mamonhoc"].Value.ToString();
                    //connect
                    OpenConnection();
                    //command
                    string sql = "delete from bangdiem where masinhvien = @masinhvien and mamonhoc = @mamonhoc";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
                    cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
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
            txt_diemketthuc.Enabled = true;
            cbo_lop.Enabled = true;
            cbo_hocky.Enabled = true;
            cbo_sinhvien.Enabled = true;
            cbo_monhoc.Enabled = true;
            txt_diemketthuc.Text = "";
            cbo_lop.Text = "---Lớp---";
            cbo_hocky.Text = "---Học kỳ---";
            cbo_sinhvien.Text = "---Mã SV---";
            cbo_monhoc.Text = "---Môn học---";
        }

        private void btn_nhapexcel_Click(object sender, EventArgs e)
        {
            ReadExcel();
        }

        private void ReadExcel()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Chọn tệp Excel",
                Filter = "Excel Files|*.xls;*.xlsx",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filename = openFileDialog.FileName;
                Microsoft.Office.Interop.Excel.Application Excel = new Microsoft.Office.Interop.Excel.Application(); // Tạo một ứng dụng Excel mới
                Microsoft.Office.Interop.Excel.Workbook workbook = Excel.Workbooks.Open(filename);
                //đọc dữ liệu từng sheet của excel
                foreach (Microsoft.Office.Interop.Excel.Worksheet wsheet in Excel.Worksheets)
                {
                    int i = 4;  //để đọc từng dòng của sheet bắt đầu từ dòng số 4
                    while (true)
                    {
                        // Lấy dữ liệu từng ô, kiểm tra nếu null thì chuyển thành chuỗi rỗng
                        string tenlop = wsheet.Cells[i, 1]?.Value?.ToString() ?? "";
                        string tenhocky = wsheet.Cells[i, 2]?.Value?.ToString() ?? "";
                        string masinhvien = wsheet.Cells[i, 3]?.Value?.ToString() ?? "";
                        string hoten = wsheet.Cells[i, 4]?.Value?.ToString() ?? "";
                        string tenmonhoc = wsheet.Cells[i, 5]?.Value?.ToString() ?? "";
                        string sotinchi = wsheet.Cells[i, 6]?.Value?.ToString() ?? "";
                        string diemketthuc = wsheet.Cells[i, 9]?.Value?.ToString() ?? "";

                        // Kiểm tra nếu dòng rỗng thì thoát vòng lặp
                        if (string.IsNullOrWhiteSpace(masinhvien) &&
                            string.IsNullOrWhiteSpace(hoten))
                        {
                            break;
                        }
                        //connect
                        OpenConnection();
                        // Lấy mã học kỳ và mã môn học từ database
                        string mahocky = GetMaHocKy(tenhocky, con);
                        string mamonhoc = GetMaMonHoc(tenmonhoc, con);

                        // Kiểm tra sinh viên đã có điểm môn học trong học kỳ chưa
                        string checkSql = "SELECT COUNT(*) FROM bangdiem WHERE masinhvien = @masinhvien AND mamonhoc = @mamonhoc AND mahocky = @mahocky";
                        SqlCommand checkCmd = new SqlCommand(checkSql, con);
                        checkCmd.Parameters.AddWithValue("@masinhvien", masinhvien);
                        checkCmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
                        checkCmd.Parameters.AddWithValue("@mahocky", mahocky);

                        int count = (int)checkCmd.ExecuteScalar();

                        if (count == 0)
                        {
                            MessageBox.Show("Yêu cầu nhập đúng học kỳ và môn học của sinh viên " + hoten, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            CloseConnection();
                            return;
                        }
                        //command
                        string sql = "update bangdiem set diemketthuc = @diemketthuc where masinhvien = @masinhvien and mamonhoc = @mamonhoc";
                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@diemketthuc", diemketthuc);
                        cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
                        cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
                        cmd.ExecuteNonQuery();
                        //closecon
                        CloseConnection();

                        i++;
                    }
                }
                load_table();
                MessageBox.Show("Nhập dữ liệu từ Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Chưa chọn file");
            }
        }

        private string GetMaHocKy(string tenhocky, SqlConnection con)
        {
            string query = "SELECT mahocky FROM hocky WHERE tenhocky = @tenhocky";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@tenhocky", tenhocky);
                object result = cmd.ExecuteScalar();
                return result?.ToString();
            }
        }

        private string GetMaMonHoc(string tenmonhoc, SqlConnection con)
        {
            string query = "SELECT mamonhoc FROM monhoc WHERE tenmonhoc = @tenmonhoc";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@tenmonhoc", tenmonhoc);
                object result = cmd.ExecuteScalar();
                return result?.ToString();
            }
        }

        private void cbo_lop_tk_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cbo_dienthi_tk_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        // Hàm lọc chung
        private void LoadData()
        {
            String sql = "SELECT " +
             "    l.tenlop, " +
             "    bd.mahocky, " +
             "    hk.tenhocky, " +
             "    bd.masinhvien, " +
             "    sv.hoten, " +
             "    bd.mamonhoc, " +
             "    mh.tenmonhoc, " +
             "    tc.sotinchi, " +
             "    bd.diemketthuc, " +
             "    bd.diemtongket " +
             "FROM bangdiem bd " +
             "JOIN sinhvien sv ON bd.masinhvien = sv.masinhvien " +
             "JOIN lop l ON sv.malop = l.malop " +
             "JOIN hocky hk ON bd.mahocky = hk.mahocky " +
             "JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc " +
             "JOIN tinchi tc ON  mh.matinchi = tc.matinchi " +
             "WHERE 1=1"; // dễ thêm điều kiện

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            // --- Điều kiện theo lớp
            if (cbo_lop_tk.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cbo_lop_tk.SelectedItem;
                if (drv != null && drv["malop"] != DBNull.Value)
                {
                    int malop = Convert.ToInt32(drv["malop"]);
                    sql += " AND sv.malop = @malop";
                    cmd.Parameters.AddWithValue("@malop", malop);
                }
            }

            // --- Điều kiện theo điểm
            if (!string.IsNullOrEmpty(cbo_dienthi_tk.Text))
            {
                if (cbo_dienthi_tk.Text == "Chưa nhập")
                {
                    sql += " AND (bd.diemketthuc IS NULL)";
                }
                else if (cbo_dienthi_tk.Text == "Đã nhập")
                {
                    sql += " AND (bd.diemketthuc IS NOT NULL)";
                }
            }

            sql += " ORDER BY sv.hoten";

            // Load data
            OpenConnection();
            cmd.CommandText = sql;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);
            CloseConnection();

            // Thêm cột STT
            if (!tb.Columns.Contains("STT"))
                tb.Columns.Add("STT", typeof(int));

            for (int i = 0; i < tb.Rows.Count; i++)
                tb.Rows[i]["STT"] = i + 1;

            dataGridView1.DataSource = tb;
        }

        private void cbo_monhoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocSinhVien();
        }

        private void LocSinhVien()
        {
            // Lấy mã lớp và mã môn học
            string malop = (cbo_lop.SelectedValue is DataRowView drvLop) ? drvLop["malop"].ToString() : cbo_lop.SelectedValue?.ToString();
            string mamonhoc = (cbo_monhoc.SelectedValue is DataRowView drvMon) ? drvMon["mamonhoc"].ToString() : cbo_monhoc.SelectedValue?.ToString();

            // Mở kết nối
            OpenConnection();

            // Câu truy vấn cơ bản
            string sql = "SELECT sv.masinhvien, sv.hoten FROM sinhvien sv WHERE 1=1";

            // Nếu có chọn lớp
            if (!string.IsNullOrEmpty(malop) && malop != "---Mã lớp---")
            {
                sql += " AND sv.malop = @malop";
            }

            // Nếu có chọn môn học
            if (!string.IsNullOrEmpty(mamonhoc) && mamonhoc != "---Mã môn---")
            {
                sql += @"
                AND sv.masinhvien NOT IN (
                    SELECT bd.masinhvien FROM bangdiem bd WHERE bd.mamonhoc = @mamonhoc
                )";
            }

            SqlCommand cmd = new SqlCommand(sql, con);

            // Gán tham số nếu có
            if (!string.IsNullOrEmpty(malop) && malop != "---Mã lớp---")
                cmd.Parameters.AddWithValue("@malop", malop);

            if (!string.IsNullOrEmpty(mamonhoc) && mamonhoc != "---Mã môn---")
                cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);

            // Lấy dữ liệu
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);

            // Đóng kết nối
            CloseConnection();

            // Tạo DataTable mới gán vào ComboBox
            DataTable tbNew = new DataTable();
            tbNew.Columns.Add("masinhvien", typeof(string));
            tbNew.Columns.Add("hoten", typeof(string));

            tbNew.Rows.Add("---Mã SV---", "");

            foreach (DataRow row in tb.Rows)
            {
                tbNew.Rows.Add(row["masinhvien"].ToString(), row["hoten"].ToString());
            }

            cbo_sinhvien.DataSource = tbNew;
            cbo_sinhvien.DisplayMember = "masinhvien";
            cbo_sinhvien.ValueMember = "hoten";
            cbo_sinhvien.SelectedIndex = 0;
        }
    }
}
