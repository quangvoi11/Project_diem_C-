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
    public partial class diemthilai: UserControl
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

        public diemthilai()
        {
            InitializeComponent();
            load_comboBox_lop();
            load_comboBox_hocky();
            load_comboBox_monhoc();
            load_comboBox_sinhvien();
            load_comboBox_giangvien();
            load_table();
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

        public void load_comboBox_giangvien()
        {
            //connect
            OpenConnection();
            //command 
            string sql = "select * from giangvien";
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
            r["magiangvien"] = DBNull.Value;
            r["hoten"] = "---Giảng viên---";
            tb.Rows.InsertAt(r, 0);
            //comboBox
            cbo_giangvien.DataSource = tb;
            cbo_giangvien.ValueMember = "magiangvien";
            cbo_giangvien.DisplayMember = "hoten";
        }

        public void load_table()
        {
            //connect
            OpenConnection();
            //command 
            String sql = "SELECT " +
             "    l.tenlop, " +
             "    lsd.mahocky, " +
             "    hk.tenhocky, " +
             "    lsd.masinhvien, " +
             "    sv.hoten, " +
             "    lsd.mamonhoc, " +
             "    mh.tenmonhoc, " +
             "    tc.sotinchi, " +
             "    lsd.diemcu, " +
             "    lsd.diemmoi, " +
             "    lsd.nguoicapnhat, " +
             "    lsd.ngaycapnhat " +
             "FROM lichsudiem lsd " +
             "JOIN sinhvien sv ON lsd.masinhvien = sv.masinhvien " +
             "JOIN lop l ON sv.malop = l.malop " +
             "JOIN hocky hk ON lsd.mahocky = hk.mahocky " +
             "JOIN monhoc mh ON lsd.mamonhoc = mh.mamonhoc " +
             "JOIN tinchi tc ON  mh.matinchi = tc.matinchi " +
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
            //        WHERE d.masinhvien = @masinhvien AND d.diemchu = 'F' AND d.lanthi = 1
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                cbo_lop.Enabled = false;
                cbo_hocky.Enabled = false;
                cbo_sinhvien.Enabled = false;
                cbo_monhoc.Enabled = false;
                cbo_giangvien.Enabled = false;
            }

            cbo_lop.Text = dataGridView1.Rows[i].Cells["tenlop"].Value.ToString();
            cbo_hocky.Text = dataGridView1.Rows[i].Cells["tenhocky"].Value.ToString();
            cbo_sinhvien.Text = dataGridView1.Rows[i].Cells["masinhvien"].Value.ToString();
            cbo_monhoc.Text = dataGridView1.Rows[i].Cells["tenmonhoc"].Value.ToString();
            cbo_giangvien.Text = dataGridView1.Rows[i].Cells["nguoicapnhat"].Value.ToString();

            txt_diemmoi.Text = dataGridView1.Rows[i].Cells["diemmoi"].Value.ToString();

            txt_hoten.Text = dataGridView1.Rows[i].Cells["hoten"].Value.ToString();
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            //var
            string masinhvien = cbo_sinhvien.Text;
            string mahocky = cbo_hocky.SelectedValue?.ToString();
            string mamonhoc = cbo_monhoc.SelectedValue?.ToString();
            decimal diemmoi;
            string giangvien = cbo_giangvien.Text;

            if (string.IsNullOrEmpty(masinhvien) ||
                string.IsNullOrEmpty(mamonhoc) ||
                !decimal.TryParse(txt_diemmoi.Text, out diemmoi) ||
                string.IsNullOrEmpty(giangvien))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OpenConnection();

            string checkQuery = @"
                SELECT COUNT(*) FROM bangdiem
                WHERE masinhvien = @masinhvien AND mahocky = @mahocky AND mamonhoc = @mamonhoc AND lanthi = 1";
            SqlCommand checkCmd = new SqlCommand(checkQuery, con);
            checkCmd.Parameters.AddWithValue("@masinhvien", masinhvien);
            checkCmd.Parameters.AddWithValue("@mahocky", mahocky);
            checkCmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);

            int count = (int)checkCmd.ExecuteScalar();

            if (count == 0)
            {
                MessageBox.Show("Chỉ có thể thêm khi lần thi là 1!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CloseConnection();
                return;
            }

            string query = @"
                INSERT INTO lichsudiem (masinhvien,mahocky, mamonhoc, diemcu, diemmoi, nguoicapnhat)
                SELECT masinhvien, mahocky, mamonhoc, diemketthuc, @diemmoi, @nguoicapnhat
                FROM bangdiem WHERE masinhvien = @masinhvien AND mamonhoc = @mamonhoc;

                UPDATE BangDiem SET diemketthuc = @diemmoi, lanthi = 2 
                WHERE masinhvien = @masinhvien AND mahocky = @mahocky AND mamonhoc = @mamonhoc;";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
            cmd.Parameters.AddWithValue("@mahocky", mahocky);
            cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
            cmd.Parameters.AddWithValue("@diemmoi", diemmoi);
            cmd.Parameters.AddWithValue("@nguoicapnhat", giangvien);

            cmd.ExecuteNonQuery();
            CloseConnection();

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
                string diemmoi = txt_diemmoi.Text;
                if (string.IsNullOrEmpty(masinhvien) ||
                    string.IsNullOrEmpty(mahocky) ||
                    string.IsNullOrEmpty(mamonhoc) ||
                    string.IsNullOrEmpty(diemmoi))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //connect
                OpenConnection();
                //command
                string sql = "update lichsudiem set diemmoi = @diemmoi where masinhvien = @masinhvien and mamonhoc = @mamonhoc";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@diemmoi", diemmoi);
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
                    string sql = "delete from lichsudiem where masinhvien = @masinhvien and mamonhoc = @mamonhoc";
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
            txt_diemmoi.Enabled = true;
            cbo_lop.Enabled = true;
            cbo_hocky.Enabled = true;
            cbo_sinhvien.Enabled = true;
            cbo_monhoc.Enabled = true;
            cbo_giangvien.Enabled = true;
            txt_diemmoi.Text = "";
            cbo_lop.Text = "---Lớp---";
            cbo_hocky.Text = "---Học kỳ---";
            cbo_sinhvien.Text = "---Mã SV---";
            cbo_monhoc.Text = "---Môn học---";
            cbo_giangvien.Text = "---Giảng viên---";
        }

        private void txt_diemmoi_KeyPress(object sender, KeyPressEventArgs e)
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
                        string diemmoi = wsheet.Cells[i, 12]?.Value?.ToString() ?? "";
                        string giangvien = wsheet.Cells[i, 13]?.Value?.ToString() ?? "";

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

                        string checkQuery = @"
                            SELECT COUNT(*) FROM bangdiem
                            WHERE masinhvien = @masinhvien AND mahocky = @mahocky AND mamonhoc = @mamonhoc AND lanthi = 1";
                        SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                        checkCmd.Parameters.AddWithValue("@masinhvien", masinhvien);
                        checkCmd.Parameters.AddWithValue("@mahocky", mahocky);
                        checkCmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);

                        int count = (int)checkCmd.ExecuteScalar();

                        if (count == 0)
                        {
                            MessageBox.Show("Chỉ có thể thêm khi lần thi là 1!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            CloseConnection();
                            return;
                        }

                        string query = @"
                            INSERT INTO lichsudiem (masinhvien,mahocky, mamonhoc, diemcu, diemmoi, nguoicapnhat)
                            SELECT masinhvien, mahocky, mamonhoc, diemketthuc, @diemmoi, @nguoicapnhat
                            FROM bangdiem WHERE masinhvien = @masinhvien AND mamonhoc = @mamonhoc;

                            UPDATE BangDiem SET diemketthuc = @diemmoi, lanthi = 2 
                            WHERE masinhvien = @masinhvien AND mahocky = @mahocky AND mamonhoc = @mamonhoc;";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
                        cmd.Parameters.AddWithValue("@mahocky", mahocky);
                        cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
                        cmd.Parameters.AddWithValue("@diemmoi", diemmoi);
                        cmd.Parameters.AddWithValue("@nguoicapnhat", giangvien);

                        cmd.ExecuteNonQuery();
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
                AND sv.masinhvien IN (
                    SELECT bd.masinhvien FROM bangdiem bd WHERE bd.mamonhoc = @mamonhoc AND bd.diemchu = 'F' AND bd.lanthi = 1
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

        private void txt_hoten_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
