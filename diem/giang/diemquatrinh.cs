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
    public partial class diemquatrinh : UserControl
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

        public diemquatrinh()
        {
            InitializeComponent();
            load_comboBox_lop();
            load_comboBox_hocky();
            load_comboBox_monhoc();
            load_comboBox_sinhvien();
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
             "    bd.diemchuyencan, " +
             "    bd.diemgiuaky " +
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
            //    // Lấy mã lớp và mã môn học
            //    string malop = (cbo_lop.SelectedValue is DataRowView drv) ? drv["malop"].ToString() : cbo_lop.SelectedValue?.ToString();
            //    string mamonhoc = cbo_monhoc.SelectedValue?.ToString();

            //    // Mở kết nối
            //    OpenConnection();

            //    // Viết câu truy vấn
            //    string sql = @"
            //SELECT sv.masinhvien, sv.hoten 
            //FROM sinhvien sv
            //WHERE sv.malop = @malop";

            //    if (!string.IsNullOrEmpty(mamonhoc))
            //    {
            //        sql += @"
            //AND sv.masinhvien NOT IN (
            //    SELECT d.masinhvien
            //    FROM bangdiem d
            //    WHERE d.mamonhoc = @mamonhoc
            //)";
            //    }

            //    SqlCommand cmd = new SqlCommand(sql, con);
            //    cmd.Parameters.AddWithValue("@malop", malop);
            //    if (!string.IsNullOrEmpty(mamonhoc))
            //    {
            //        cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
            //    }

            //    // Lấy dữ liệu
            //    SqlDataAdapter da = new SqlDataAdapter(cmd);
            //    DataTable tb = new DataTable();
            //    da.Fill(tb);

            //    // Đóng kết nối
            //    CloseConnection();

            //    // Tạo bảng mới gán vào combobox sinh viên
            //    DataTable tbNew = new DataTable();
            //    tbNew.Columns.Add("masinhvien", typeof(string));
            //    tbNew.Columns.Add("hoten", typeof(string));

            //    // Dòng mặc định đầu tiên
            //    tbNew.Rows.Add("---Mã SV---", "");

            //    foreach (DataRow row in tb.Rows)
            //    {
            //        tbNew.Rows.Add(row["masinhvien"].ToString(), row["hoten"].ToString());
            //    }

            //    // Gán vào ComboBox
            //    cbo_sinhvien.DataSource = tbNew;
            //    cbo_sinhvien.DisplayMember = "masinhvien";
            //    cbo_sinhvien.ValueMember = "hoten";
            //    cbo_sinhvien.SelectedIndex = 0;
            LocSinhVien();
        }

        private void cbo_sinhvien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo_sinhvien.SelectedIndex < 1 || cbo_sinhvien.SelectedValue == null)
            {
                txt_hoten.Text = "";
            }
            else txt_hoten.Text = cbo_sinhvien.SelectedValue.ToString();
               
            //string masinhvien = cbo_sinhvien.Text;
            ////connect
            //OpenConnection();
            ////command 
            //string sql = @"
            //    SELECT mh.mamonhoc, mh.tenmonhoc
            //    FROM monhoc mh
            //    WHERE mh.mamonhoc NOT IN (
            //        SELECT d.mamonhoc
            //        FROM bangdiem d
            //        WHERE d.masinhvien = @masinhvien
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

        private void txt_diemchuyencan_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txt_diemgiuaky_KeyPress(object sender, KeyPressEventArgs e)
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

        private void btn_them_Click(object sender, EventArgs e)
        {
            string masinhvien = cbo_sinhvien.Text;
            string mahocky = cbo_hocky.SelectedValue?.ToString();
            string mamonhoc = cbo_monhoc.SelectedValue?.ToString();
            string diemchuyencan = txt_diemchuyencan.Text;
            string diemgiuaky = txt_diemgiuaky.Text;
            if (string.IsNullOrEmpty(masinhvien) ||
                string.IsNullOrEmpty(mahocky) ||
                string.IsNullOrEmpty(mamonhoc) ||
                string.IsNullOrEmpty(diemchuyencan) ||
                string.IsNullOrEmpty(diemgiuaky))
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
            string checkSql = "SELECT COUNT(*) FROM bangdiem WHERE masinhvien = @masinhvien AND mamonhoc = @mamonhoc";
            SqlCommand checkCmd = new SqlCommand(checkSql, con);
            checkCmd.Parameters.AddWithValue("@masinhvien", masinhvien);
            checkCmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);

            int count = (int)checkCmd.ExecuteScalar();

            if (count > 0)
            {
                MessageBox.Show("Sinh viên "+ tensinhvien +" đã có điểm môn "+ tenmonhoc + " trong " + tenhocky, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CloseConnection();
                return;
            }
            //command
            string sql = "insert into bangdiem(masinhvien, mahocky, mamonhoc, diemchuyencan, diemgiuaky) values (@masinhvien, @mahocky, @mamonhoc, @diemchuyencan, @diemgiuaky)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
            cmd.Parameters.AddWithValue("@mahocky", mahocky);
            cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
            cmd.Parameters.AddWithValue("@diemchuyencan", diemchuyencan);
            cmd.Parameters.AddWithValue("@diemgiuaky", diemgiuaky);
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
                string diemchuyencan = txt_diemchuyencan.Text;
                string diemgiuaky = txt_diemgiuaky.Text;
                if (string.IsNullOrEmpty(masinhvien) ||
                    string.IsNullOrEmpty(mahocky) ||
                    string.IsNullOrEmpty(mamonhoc) ||
                    string.IsNullOrEmpty(diemchuyencan) ||
                    string.IsNullOrEmpty(diemgiuaky))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //connect
                OpenConnection();
                //command
                string sql = "update bangdiem set diemchuyencan = @diemchuyencan, diemgiuaky = @diemgiuaky where masinhvien = @masinhvien and mamonhoc = @mamonhoc";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@diemchuyencan", diemchuyencan);
                cmd.Parameters.AddWithValue("@diemgiuaky", diemgiuaky);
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

            txt_diemchuyencan.Enabled = true;
            txt_diemgiuaky.Enabled = true;
            cbo_lop.Enabled = true;
            cbo_hocky.Enabled = true;
            cbo_sinhvien.Enabled = true;
            cbo_monhoc.Enabled = true;
            txt_diemchuyencan.Text = "";
            txt_diemgiuaky.Text = "";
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
                        string diemchuyencan = wsheet.Cells[i, 7]?.Value?.ToString() ?? "";
                        string diemgiuaky = wsheet.Cells[i, 8]?.Value?.ToString() ?? "";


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
                        string checkSql = "SELECT COUNT(*) FROM bangdiem WHERE masinhvien = @masinhvien AND mamonhoc = @mamonhoc";
                        SqlCommand checkCmd = new SqlCommand(checkSql, con);
                        checkCmd.Parameters.AddWithValue("@masinhvien", masinhvien);
                        checkCmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);

                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Sinh viên " + hoten + " đã có điểm môn " + tenmonhoc + " trong " + tenhocky, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            CloseConnection();
                            return;
                        }
                        //command
                        string sql = "insert into bangdiem(masinhvien, mahocky, mamonhoc, diemchuyencan, diemgiuaky) values (@masinhvien, @mahocky, @mamonhoc, @diemchuyencan, @diemgiuaky)";
                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
                        cmd.Parameters.AddWithValue("@mahocky", mahocky);
                        cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
                        cmd.Parameters.AddWithValue("@diemchuyencan", diemchuyencan);
                        cmd.Parameters.AddWithValue("@diemgiuaky", diemgiuaky);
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


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0) {
                cbo_lop.Enabled = false;
                cbo_hocky.Enabled = false;
                cbo_sinhvien.Enabled = false;
                cbo_monhoc.Enabled = false;
            } 

            cbo_lop.Text = dataGridView1.Rows[i].Cells["tenlop"].Value.ToString();
            cbo_hocky.Text = dataGridView1.Rows[i].Cells["tenhocky"].Value.ToString();
            cbo_sinhvien.Text = dataGridView1.Rows[i].Cells["masinhvien"].Value.ToString();
            cbo_monhoc.Text = dataGridView1.Rows[i].Cells["tenmonhoc"].Value.ToString();

            txt_diemchuyencan.Text = dataGridView1.Rows[i].Cells["diemchuyencan"].Value.ToString();
            txt_diemgiuaky.Text = dataGridView1.Rows[i].Cells["diemgiuaky"].Value.ToString();

            txt_hoten.Text = dataGridView1.Rows[i].Cells["hoten"].Value.ToString();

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
