using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using xls = Microsoft.Office.Interop.Excel;

namespace diem.vu
{
    public partial class lop : UserControl
    {
        private SqlConnection con = quanlydiem.con;

        private void OpenConnection()
        {
            if (con.State == ConnectionState.Closed) con.Open();
        }

        private void CloseConnection()
        {
            if (con.State == ConnectionState.Open) con.Close();
        }
        private void LoadCombo()
        {
            OpenConnection();

            // Load mã ngành từ bảng NGANH
            string sqlNganh = "SELECT manganh, tennganh FROM nganh";
            SqlDataAdapter da = new SqlDataAdapter(sqlNganh, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cbmanganh.DataSource = dt;
            cbmanganh.DisplayMember = "tennganh";
            cbmanganh.ValueMember = "manganh";

            // Load mã khóa học từ bảng KHOAHOC
            string sqlKhoaHoc = "SELECT makhoahoc, tenkhoahoc FROM khoahoc";
            da = new SqlDataAdapter(sqlKhoaHoc, con);
            dt = new DataTable();
            da.Fill(dt);
            cbmakhoahoc.DataSource = dt;
            cbmakhoahoc.DisplayMember = "tenkhoahoc";
            cbmakhoahoc.ValueMember = "makhoahoc";

            // Load mã hệ đào tạo từ bảng HEDAOTAO
            string sqlHeDaoTao = "SELECT mahedaotao, tenhedaotao FROM hedaotao";
            da = new SqlDataAdapter(sqlHeDaoTao, con);
            dt = new DataTable();
            da.Fill(dt);
            cbmahedaotao.DataSource = dt;
            cbmahedaotao.DisplayMember = "tenhedaotao";
            cbmahedaotao.ValueMember = "mahedaotao";

            CloseConnection();
        }

        public void LoadTable()

        {
            OpenConnection();

            string sql = @"
    SELECT l.*, 
    n.tennganh AS 'Tên Ngành',
    k.tenkhoahoc AS 'Tên Khóa Học',
    h.tenhedaotao AS 'Tên Hệ Đào Tạo'
FROM 
    lop l
LEFT JOIN 
    nganh n ON l.manganh = n.manganh
LEFT JOIN 
    khoahoc k ON l.makhoahoc = k.makhoahoc
LEFT JOIN 
    hedaotao h ON l.mahedaotao = h.mahedaotao; ";

            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            // Đổ dữ liệu vào DataGridView
            dataGridView1.DataSource = dt;

            CloseConnection();
        }


        public lop()
        {
            InitializeComponent();
            LoadCombo();
            LoadData();
            LoadTable();
        }
        private void LoadData()
        {
            OpenConnection();
            string sql = "SELECT * FROM lop";
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            CloseConnection();
        }
        public bool  check_duplicate(int malop)
        {
            try
            {
                // Mở kết nối
                OpenConnection();

                // Câu lệnh kiểm tra trùng mã lớp
                string sql = "SELECT COUNT(*) FROM lop WHERE malop = @malop";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@malop", malop);

                int count = (int)cmd.ExecuteScalar();

                // Đóng kết nối
                CloseConnection();

                if (count > 0)
                {
                    MessageBox.Show("Mã lớp đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return true ;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kiểm tra trùng mã lớp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CloseConnection();
            }

            return false;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmalop.Text) || string.IsNullOrEmpty(txttenlop.Text) ||
        cbmanganh.SelectedValue == null || cbmakhoahoc.SelectedValue == null || cbmahedaotao.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtmalop.Text, out int malop))
            {
                MessageBox.Show("Mã lớp phải là số nguyên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra trùng mã lớp
            if (check_duplicate(malop)) return;


            OpenConnection();
            string sql = "INSERT INTO lop VALUES (@malop, @tenlop, @manganh, @makhoahoc, @mahedaotao)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@malop", txtmalop.Text);
            cmd.Parameters.AddWithValue("@tenlop", txttenlop.Text);
            cmd.Parameters.AddWithValue("@manganh", cbmanganh.SelectedValue);
            cmd.Parameters.AddWithValue("@makhoahoc", cbmakhoahoc.SelectedValue);
            cmd.Parameters.AddWithValue("@mahedaotao", cbmahedaotao.SelectedValue);
            cmd.ExecuteNonQuery();
            CloseConnection();

            MessageBox.Show("Thêm thành công!");
            LoadData();
            LoadTable();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            OpenConnection();
            string sql = "UPDATE lop SET tenlop = @tenlop, manganh = @manganh, makhoahoc = @makhoahoc, mahedaotao = @mahedaotao WHERE malop = @malop";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@malop", txtmalop.Text);
            cmd.Parameters.AddWithValue("@tenlop", txttenlop.Text);
            cmd.Parameters.AddWithValue("@manganh", cbmanganh.SelectedValue);
            cmd.Parameters.AddWithValue("@makhoahoc", cbmakhoahoc.SelectedValue);
            cmd.Parameters.AddWithValue("@mahedaotao", cbmahedaotao.SelectedValue);
            cmd.ExecuteNonQuery();
            CloseConnection();

            MessageBox.Show("Sửa thành công!");
            LoadData();
            LoadTable();
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {

            OpenConnection();



            try
            {
                string maLop = txtmalop.Text;


                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa lớp và sinh viên , các dữ liệu liên quan không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {

                    string sqlDeleteBangDiem = @"
                    DELETE FROM bangdiem
                    WHERE masinhvien IN (
                        SELECT masinhvien FROM sinhvien WHERE malop = @MaLop
                    )";
                    using (SqlCommand cmd = new SqlCommand(sqlDeleteBangDiem, con))
                    {
                        cmd.Parameters.AddWithValue("@MaLop", maLop);
                        int rowsAffectedBangDiem = cmd.ExecuteNonQuery();


                    }


                    string sqlDeleteSinhVien = "DELETE FROM sinhvien WHERE MaLop = @MaLop";
                    using (SqlCommand cmd = new SqlCommand(sqlDeleteSinhVien, con))
                    {
                        cmd.Parameters.AddWithValue("@MaLop", maLop);
                        int rowsAffectedSinhVien = cmd.ExecuteNonQuery();

                    }


                    string sqlDeleteLop = "DELETE FROM lop WHERE malop = @MaLop";
                    using (SqlCommand cmd = new SqlCommand(sqlDeleteLop, con))
                    {
                        cmd.Parameters.AddWithValue("@MaLop", maLop);
                        int rowsAffectedLop = cmd.ExecuteNonQuery();

                    }



                    // Load lại dữ liệu sau khi xóa thành công
                    LoadData();
                    LoadTable();
                }
                else
                {
                    MessageBox.Show("Hủy thao tác xóa!");
                }
            }
            catch (Exception ex)
            {


                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }


            CloseConnection();

        }





        private void btn_trang_Click(object sender, EventArgs e)
        {
            txtmalop.Text = "";
            txtmalop.Enabled = true;
            txttenlop.Text = "";
            cbmanganh.SelectedIndex = -1;
            cbmakhoahoc.SelectedIndex = -1;
            cbmahedaotao.SelectedIndex = -1;
        }

        private void btn_timkiem_Click(object sender, EventArgs e)

        {
            // Lấy từ khóa từ các ô nhập liệu
            string tk = txt_timkiem.Text.Trim();  // Tìm theo mã lớp
            string tk2 = txt_timkiem2.Text.Trim(); // Tìm theo tên lớp

            // Kiểm tra nếu cả hai đều trống
            if (string.IsNullOrEmpty(tk) && string.IsNullOrEmpty(tk2))
            {
                MessageBox.Show("Vui lòng nhập thông tin tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Mở kết nối
            OpenConnection();

            // Bắt đầu câu lệnh SQL
            string sql = @"SELECT 
                        l.malop, 
                        l.tenlop, 
                        n.tennganh as 'Tên Ngành', 
                        k.tenkhoahoc as 'Tên Khóa Học', 
                        h.tenhedaotao as 'Tên Hệ Đào Tạo'
                   FROM 
                        lop l
                   JOIN 
                        nganh n ON n.manganh = l.manganh
                   JOIN 
                        khoahoc k ON k.makhoahoc = l.makhoahoc
                   JOIN 
                        hedaotao h ON h.mahedaotao = l.mahedaotao
                   WHERE 
                        (@tk = '' OR l.malop LIKE @tk) 
                   AND 
                        (@tk2 = '' OR l.tenlop LIKE @tk2)";

            // Tạo command và thêm tham số
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@tk", "%" + tk + "%");
            cmd.Parameters.AddWithValue("@tk2", "%" + tk2 + "%");

            // Adapter để đổ dữ liệu vào DataTable
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);

            // Đóng kết nối
            CloseConnection();

            // Kiểm tra nếu không tìm thấy dữ liệu
            if (tb.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Đổ dữ liệu vào DataGridView
            dataGridView1.DataSource = tb;
            dataGridView1.Refresh();
        }





        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            if (index >= 0)
            {
                txtmalop.Enabled = false;
                txtmalop.Text = dataGridView1.Rows[index].Cells["malop"].Value.ToString();
                txttenlop.Text = dataGridView1.Rows[index].Cells["tenlop"].Value.ToString();
                cbmanganh.SelectedValue = dataGridView1.Rows[index].Cells["manganh"].Value;
                cbmakhoahoc.SelectedValue = dataGridView1.Rows[index].Cells["makhoahoc"].Value;
                cbmahedaotao.SelectedValue = dataGridView1.Rows[index].Cells["mahedaotao"].Value;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắn chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        private void btn_nhapexcel_Click(object sender, EventArgs e)
        {
            ReadExcel();
        }
        public void ExportExcel(DataTable tb, string sheetname)
        {
            //Tạo các đối tượng Excel

            Microsoft.Office.Interop.Excel.Application oExcel = new Microsoft.Office.Interop.Excel.Application();
            Microsoft.Office.Interop.Excel.Workbooks oBooks;
            Microsoft.Office.Interop.Excel.Sheets oSheets;
            Microsoft.Office.Interop.Excel.Workbook oBook;
            Microsoft.Office.Interop.Excel.Worksheet oSheet;
            //Tạo mới một Excel WorkBook 
            oExcel.Visible = true;
            oExcel.DisplayAlerts = false;
            oExcel.Application.SheetsInNewWorkbook = 1;
            oBooks = oExcel.Workbooks;
            oBook = (Microsoft.Office.Interop.Excel.Workbook)(oExcel.Workbooks.Add(Type.Missing));
            oSheets = oBook.Worksheets;
            oSheet = (Microsoft.Office.Interop.Excel.Worksheet)oSheets.get_Item(1);
            oSheet.Name = sheetname;
            // Tạo phần đầu nếu muốn
            Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "G1");
            head.MergeCells = true;
            head.Value2 = "THỐNG KÊ DANH SÁCH LỚP";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = "18";
            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            // Tạo tiêu đề cột 
            //Microsoft.Office.Interop.Excel.Range cl1 = oSheet.get_Range("A3", "A3");
            //cl1.Value2 = "STT";
            //cl1.ColumnWidth = 7.5;
            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("A3", "A3");
            cl2.Value2 = "MÃ LỚP";
            cl2.ColumnWidth = 25.0;
            Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("B3", "B3");
            cl3.Value2 = "TÊN lỚP";
            cl3.ColumnWidth = 40.0;
            Microsoft.Office.Interop.Excel.Range cl4 = oSheet.get_Range("C3", "C3");
            cl4.Value2 = "TÊN NGÀNH";
            cl4.ColumnWidth = 15.0;
            Microsoft.Office.Interop.Excel.Range cl5 = oSheet.get_Range("D3", "D3");
            cl5.Value2 = "TÊN KHÓA HỌC";
            cl5.ColumnWidth = 25.0;
            Microsoft.Office.Interop.Excel.Range cl6 = oSheet.get_Range("E3", "E3");
            cl6.Value2 = "TÊN HỆ ĐÀO TẠO";
            cl6.ColumnWidth = 15.0;
            ////Microsoft.Office.Interop.Excel.Range cl6_1 = oSheet.get_Range("F4", "F1000");
            ////cl6_1.Columns.NumberFormat = "dd/mm/yyyy";
            //Microsoft.Office.Interop.Excel.Range cl7 = oSheet.get_Range("F3", "F3");
            //cl7.Value2 = "ĐIỆN THOẠI";
            //cl7.ColumnWidth = 15.0;

            //Microsoft.Office.Interop.Excel.Range cl8 = oSheet.get_Range("G3", "G3");
            //cl8.Value2 = "MAIL";
            //cl8.ColumnWidth = 25.0;

            //Microsoft.Office.Interop.Excel.Range cl9 = oSheet.get_Range("H3", "H3");
            //cl9.Value2 = "TÊN LỚP";
            //cl9.ColumnWidth = 10;
            //Microsoft.Office.Interop.Excel.Range cl8 = oSheet.get_Range("H3", "H3");
            //cl8.Value2 = "GHI CHÚ";
            //cl8.ColumnWidth = 15.0;
            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "G3");
            rowHead.Font.Bold = true;
            // Kẻ viền
            rowHead.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;
            // Thiết lập màu nền
            rowHead.Interior.ColorIndex = 15;
            rowHead.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            // Tạo mảng đối tượng để lưu dữ toàn bồ dữ liệu trong DataTable,
            // vì dữ liệu được được gán vào các Cell trong Excel phải thông qua object thuần.
            object[,] arr = new object[tb.Rows.Count, tb.Columns.Count];
            for (int r = 0; r < tb.Rows.Count; r++)
            {
                DataRow dr = tb.Rows[r];
                arr[r, 0] = dr["malop"];
                arr[r, 1] = dr["tenlop"];
                arr[r, 2] = dr["tennganh"];
                arr[r, 3] = dr["tenkhoahoc"];
                arr[r, 4] = dr["tenhedaotao"];

            }

            int rowStart = 4;
            int columnStart = 1;
            int rowEnd = rowStart + tb.Rows.Count - 1;
            int columnEnd = tb.Columns.Count;

            // Ô bắt đầu điền dữ liệu
            Microsoft.Office.Interop.Excel.Range c1 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowStart, columnStart];
            // Ô kết thúc điền dữ liệu
            Microsoft.Office.Interop.Excel.Range c2 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowEnd, columnEnd];
            // Lấy về vùng điền dữ liệu
            Microsoft.Office.Interop.Excel.Range range = oSheet.get_Range(c1, c2);
            //Điền dữ liệu vào vùng đã thiết lập
            range.Value2 = arr;
            // Kẻ viền
            range.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;
            // Căn giữa cột STT
            Microsoft.Office.Interop.Excel.Range c3 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowEnd, columnStart];
            Microsoft.Office.Interop.Excel.Range c4 = oSheet.get_Range(c1, c3);
            oSheet.get_Range(c3, c4).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
        }

        private void btn_xuatexcel_Click(object sender, EventArgs e)
        {
            //connect
            OpenConnection();
            //command //hien bang sinh vien va ten lop
            string sql = "SELECT l.*, \r\n    n.tennganh ,\r\n    k.tenkhoahoc ,\r\n    h.tenhedaotao\r\nFROM \r\n    lop l\r\nLEFT JOIN \r\n    nganh n ON l.manganh = n.manganh\r\nLEFT JOIN \r\n    khoahoc k ON l.makhoahoc = k.makhoahoc\r\nLEFT JOIN \r\n    hedaotao h ON l.mahedaotao = h.mahedaotao;";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();

            ExportExcel(tb, "DSLOP");
        }
        //private void ReadExcel()
        //{
        //    OpenFileDialog openFileDialog = new OpenFileDialog
        //    {
        //        Title = "Chọn tệp Excel",
        //        Filter = "Excel Files|*.xls;*.xlsx",
        //        Multiselect = false
        //    };

        //    if (openFileDialog.ShowDialog() == DialogResult.OK)
        //    {
        //        string filename = openFileDialog.FileName;
        //        xls.Application Excel = new xls.Application();
        //        xls.Workbook workbook = Excel.Workbooks.Open(filename);

        //        foreach (xls.Worksheet wsheet in Excel.Worksheets)
        //        {
        //            int i = 2; // Bắt đầu từ dòng 2
        //            while (true)
        //            {
        //                // Lấy dữ liệu từng ô, kiểm tra nếu null thì chuyển thành chuỗi rỗng
        //                string malopStr = wsheet.Cells[i, 1]?.Value?.ToString() ?? "";
        //                string tenlop = wsheet.Cells[i, 2]?.Value?.ToString() ?? "";
        //                string manganh = wsheet.Cells[i, 3]?.Value?.ToString() ?? "";
        //                string makhoa = wsheet.Cells[i, 4]?.Value?.ToString() ?? "";
        //                string mahedaotao = wsheet.Cells[i, 5]?.Value?.ToString() ?? "";

        //                // Nếu mã lớp trống, dừng vòng lặp
        //                if (string.IsNullOrWhiteSpace(malopStr)) break;

        //                // Chuyển đổi malop từ string sang int
        //                if (!int.TryParse(malopStr, out int malop))
        //                {
        //                    MessageBox.Show($"Mã lớp '{malopStr}' không hợp lệ! Bỏ qua dòng {i}.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                    i++;
        //                    continue;
        //                }

        //                // Kiểm tra trùng lặp
        //                check_duplicate(malop);

        //                // Kết nối database
        //                OpenConnection();

        //                // Tạo lệnh SQL
        //                string sql = "INSERT INTO lop VALUES (@malop, @tenlop, @manganh, @makhoa, @mahedaotao)";
        //                SqlCommand cmd = new SqlCommand(sql, con);
        //                cmd.Parameters.AddWithValue("@malop", malop);
        //                cmd.Parameters.AddWithValue("@tenlop", tenlop);
        //                cmd.Parameters.AddWithValue("@manganh", manganh);
        //                cmd.Parameters.AddWithValue("@makhoa", makhoa);
        //                cmd.Parameters.AddWithValue("@mahedaotao", mahedaotao);

        //                cmd.ExecuteNonQuery();
        //                CloseConnection();

        //                i++; // Chuyển sang dòng tiếp theo
        //            }
        //        }

        //        workbook.Close();
        //        Excel.Quit();
        //        LoadTable();
        //        MessageBox.Show("Nhập dữ liệu từ Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    }
        //    else
        //    {
        //        MessageBox.Show("Chưa chọn file", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //    }
        //}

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
                xls.Application Excel = new xls.Application();
                xls.Workbook workbook = Excel.Workbooks.Open(filename);

                foreach (xls.Worksheet wsheet in Excel.Worksheets)
                {
                    int i = 2; // Bắt đầu từ dòng 2
                    while (true)
                    {
                        // Lấy dữ liệu từng ô, kiểm tra nếu null thì chuyển thành chuỗi rỗng
                        string malopStr = wsheet.Cells[i, 1]?.Value?.ToString() ?? "";
                        string tenlop = wsheet.Cells[i, 2]?.Value?.ToString() ?? "";
                        string manganh = wsheet.Cells[i, 3]?.Value?.ToString() ?? "";
                        string makhoa = wsheet.Cells[i, 4]?.Value?.ToString() ?? "";
                        string mahedaotao = wsheet.Cells[i, 5]?.Value?.ToString() ?? "";

                        // Nếu mã lớp trống, dừng vòng lặp
                        if (string.IsNullOrWhiteSpace(malopStr)) break;

                        // Chuyển đổi malop từ string sang int
                        if (!int.TryParse(malopStr, out int malop))
                        {
                            MessageBox.Show($"Mã lớp '{malopStr}' không hợp lệ! Bỏ qua dòng {i}.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            i++;
                            continue;
                        }

                        // Kiểm tra trùng lặp
                        // Kiểm tra trùng lặp
                        if (check_duplicate(malop)) // Kiểm tra nếu mã lớp đã tồn tại
                        {
                            MessageBox.Show($"Mã lớp '{malop}' đã tồn tại! Bỏ qua dòng {i}.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            i++;
                            continue; // Bỏ qua dòng này và chuyển sang dòng tiếp theo
                        }


                        // Kết nối database
                        OpenConnection();

                        // Tạo lệnh SQL
                        string sql = "INSERT INTO lop VALUES (@malop, @tenlop, @manganh, @makhoa, @mahedaotao)";
                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@malop", malop);
                        cmd.Parameters.AddWithValue("@tenlop", tenlop);
                        cmd.Parameters.AddWithValue("@manganh", manganh);
                        cmd.Parameters.AddWithValue("@makhoa", makhoa);
                        cmd.Parameters.AddWithValue("@mahedaotao", mahedaotao);

                        cmd.ExecuteNonQuery();
                        CloseConnection();
                        i++; // Chuyển sang dòng tiếp theo
                    }
                }

                workbook.Close();
                Excel.Quit();
                LoadTable();
                MessageBox.Show("Nhập dữ liệu từ Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Chưa chọn file", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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

        private void txt_timkiem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("chi duoc nhap so!");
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
