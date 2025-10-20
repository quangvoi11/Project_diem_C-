using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms;
using System.Xml.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using xls = Microsoft.Office.Interop.Excel;
using System.IO;


namespace diem.vu
{
    public partial class sinhvien : UserControl
    {
        private SqlConnection con = quanlydiem.con;
        private bool CheckDuplicatePhoneAndEmail(string phone, string email)
        {
            OpenConnection();

            string sql = "SELECT COUNT(*) FROM sinhvien WHERE dienthoai = @phone OR mail = @mail";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.Parameters.AddWithValue("@mail", email);

            int count = (int)cmd.ExecuteScalar();

            CloseConnection();

            return count > 0; // Nếu > 0 là trùng
        }
        private void Load_combo()
        {
            OpenConnection();
            string query = "SELECT malop, tenlop FROM lop";
            SqlCommand command = new SqlCommand(query, con);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();

            adapter.Fill(dt);


            cbmalop.DataSource = dt;
            cbmalop.DisplayMember = "tenlop"; // Hiển thị TenLop
            cbmalop.ValueMember = "malop";
        }
        public void load_table()
        {
            //connect
            OpenConnection();
            //command 
            string sql = "select sv.masinhvien,sv.hoten,sv.ngaysinh,sv.gioitinh,sv.diachi,sv.dienthoai,sv.mail,sv.malop,l.tenlop as 'Tên Lớp'\r\nfrom sinhvien sv\r\njoin lop l on l.malop= sv.malop";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();
            //datagridview
            dataGridView1.DataSource = tb;
            dataGridView1.Refresh();
        }
       
        private bool ValidatePhoneNumber(string phone)
        {
            // Kiểm tra số điện thoại 10 số và bắt đầu bằng 09, 03, 08, 05
            string pattern = @"^(09|03|08|05)\d{8}$";
            return Regex.IsMatch(phone, pattern);
        }
        private void OpenConnection()
        {
            if (con.State == ConnectionState.Closed) con.Open();
        }
        private void CloseConnection()
        {
            if (con.State == ConnectionState.Open) con.Close();
        }
        public sinhvien()
        {
            InitializeComponent();
            load_table();
            Load_combo();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        public bool checktrungma(string masinhvien)
        {
            OpenConnection();
            string sql = " select count(*) from sinhvien where masinhvien like @masinhvien";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
            int count = (int)cmd.ExecuteScalar();
            CloseConnection();
            if (count > 0)
            {
                return true;
            }
            return false;
        }
        private void btn_them_Click(object sender, EventArgs e)
        {


            //var
            string masinhvien = txtmasinhvien.Text;
            string hoten = txthoten.Text;
            string ngaysinh = dtngaysinh.Value.ToString("yyyy-MM-dd");
            string gioitinh = cbgioitinh.SelectedItem?.ToString();
            string diachi = txtdiachi.Text;
            string dienthoai = txtdienthoai.Text;
            string mail = txtmail.Text;
            string malop = cbmalop.SelectedValue?.ToString();


            if (string.IsNullOrEmpty(masinhvien) ||
                string.IsNullOrEmpty(hoten) ||
                string.IsNullOrEmpty(ngaysinh) ||
                string.IsNullOrEmpty(gioitinh) ||
                string.IsNullOrEmpty(diachi) ||
                string.IsNullOrEmpty(dienthoai) ||
                string.IsNullOrEmpty(mail) ||
                string.IsNullOrEmpty(malop))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!dienthoai.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại chỉ được nhập số!");
                txtdienthoai.Focus(); // Đưa con trỏ về ô nhập số điện thoại
                return;
            }
            if (!ValidatePhoneNumber(dienthoai))
            {
                MessageBox.Show("Số điện thoại không hợp lệ! Số điện thoại phải là 10 số và bắt đầu bằng 09, 03, 08 hoặc 05.",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtdienthoai.Focus();
                return;
            }

            // Kiểm tra trùng số điện thoại và email
            if (CheckDuplicatePhoneAndEmail(dienthoai, mail))
            {
                MessageBox.Show("Số điện thoại hoặc email đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (checktrungma(masinhvien)) {
                MessageBox.Show($"Mã lớp đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            //connect
            OpenConnection();
                //command
                string sql = "insert into sinhvien values (@masinhvien, @hoten, @ngaysinh, @gioitinh,@diachi,@dienthoai,@mail,@malop)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
                cmd.Parameters.AddWithValue("@hoten", hoten);
                cmd.Parameters.AddWithValue("@ngaysinh", ngaysinh);
                cmd.Parameters.AddWithValue("@gioitinh", gioitinh);
                cmd.Parameters.AddWithValue("@diachi", diachi);
                cmd.Parameters.AddWithValue("@dienthoai", dienthoai);
                cmd.Parameters.AddWithValue("@mail", mail);
                cmd.Parameters.AddWithValue("@malop", malop);

                cmd.ExecuteNonQuery();
                //closecon
                CloseConnection();
                //messbox
                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load_table();
        }

        private void btn_trang_Click(object sender, EventArgs e)
        {
            txtmasinhvien.Text = "";
            txtmasinhvien.Enabled = true;
            txthoten.Text = "";
            dtngaysinh.Value = DateTime.Now;
            cbgioitinh.SelectedIndex = -1;
            txtdiachi.Text = "";
            txtdienthoai.Text = "";
            txtmail.Text = "";
            cbmalop.SelectedIndex = -1;


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtmasinhvien.Enabled = false;
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtmasinhvien.Text = row.Cells["masinhvien"].Value.ToString();
                txthoten.Text = row.Cells["hoten"].Value.ToString();
                dtngaysinh.Value = Convert.ToDateTime(row.Cells["ngaysinh"].Value);
                cbgioitinh.SelectedItem = row.Cells["gioitinh"].Value.ToString();
                txtdiachi.Text = row.Cells["diachi"].Value.ToString();
                txtdienthoai.Text = row.Cells["dienthoai"].Value.ToString();
                txtmail.Text = row.Cells["mail"].Value.ToString();
                cbmalop.SelectedValue = row.Cells["malop"].Value.ToString();



            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            string masinhvien = txtmasinhvien.Text;
            string hoten = txthoten.Text;
            string ngaysinh = dtngaysinh.Value.ToString("yyyy-MM-dd");
            string gioitinh = cbgioitinh.SelectedItem?.ToString();
            string diachi = txtdiachi.Text;
            string dienthoai = txtdienthoai.Text;
            string mail = txtmail.Text;
            string malop = cbmalop.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(masinhvien) ||
                string.IsNullOrEmpty(hoten) ||
                string.IsNullOrEmpty(ngaysinh) ||
                string.IsNullOrEmpty(gioitinh) ||
                string.IsNullOrEmpty(diachi) ||
                string.IsNullOrEmpty(dienthoai) ||
                string.IsNullOrEmpty(mail) ||
                string.IsNullOrEmpty(malop))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            OpenConnection();
            string sql = @"UPDATE sinhvien 
                   SET hoten = @hoten, ngaysinh = @ngaysinh, gioitinh = @gioitinh,
                       diachi = @diachi, dienthoai = @dienthoai, mail = @mail, malop = @malop
                   WHERE masinhvien = @masinhvien";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
            cmd.Parameters.AddWithValue("@hoten", hoten);
            cmd.Parameters.AddWithValue("@ngaysinh", ngaysinh);
            cmd.Parameters.AddWithValue("@gioitinh", gioitinh);
            cmd.Parameters.AddWithValue("@diachi", diachi);
            cmd.Parameters.AddWithValue("@dienthoai", dienthoai);
            cmd.Parameters.AddWithValue("@mail", mail);
            cmd.Parameters.AddWithValue("@malop", malop);

            cmd.ExecuteNonQuery();
            CloseConnection();

            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            load_table();
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            {
                if (string.IsNullOrEmpty(txtmasinhvien.Text))
                {
                    MessageBox.Show("Vui lòng chọn sinh viên để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận",
                                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    OpenConnection();
                    string sql = "DELETE FROM sinhvien WHERE masinhvien = @masinhvien";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@masinhvien", txtmasinhvien.Text);

                    cmd.ExecuteNonQuery(); // Thực thi lệnh SQL
                    CloseConnection();

                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    load_table(); // Load lại bảng sau khi xóa
                    btn_trang_Click(sender, e); // Xóa dữ liệu trong form
                }
            }
        }

        private void txt_timkiem_TextChanged(object sender, EventArgs e)
        {

        }


        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            string masinhvien = txt_timkiem.Text.Trim();
            string hoten = txt_timkiem2.Text.Trim();

            // Tạo câu lệnh SQL động
            string sql = "SELECT * FROM sinhvien WHERE 1=1";

            if (!string.IsNullOrEmpty(masinhvien))
            {
                sql += " AND masinhvien LIKE @masinhvien";
            }
            if (!string.IsNullOrEmpty(hoten))
            {
                sql += " AND hoten LIKE @hoten";
            }


            OpenConnection();

            SqlCommand cmd = new SqlCommand(sql, con);


            if (!string.IsNullOrEmpty(masinhvien))
            {
                cmd.Parameters.AddWithValue("@masinhvien", "%" + masinhvien + "%");
            }
            if (!string.IsNullOrEmpty(hoten))
            {
                cmd.Parameters.AddWithValue("@hoten", "%" + hoten + "%");
            }


            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);


            dataGridView1.DataSource = tb;


            CloseConnection();
            dataGridView1.Refresh();
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắn chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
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
            head.Value2 = "THỐNG KÊ DANH SÁCH SINH VIÊN";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = "18";
            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            // Tạo tiêu đề cột 
            //Microsoft.Office.Interop.Excel.Range cl1 = oSheet.get_Range("A3", "A3");
            //cl1.Value2 = "STT";
            //cl1.ColumnWidth = 7.5;
            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("A3", "A3");
            cl2.Value2 = "MÃ SINH VIÊN";

            cl2.ColumnWidth = 25.0;
            Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("B3", "B3");
            cl3.Value2 = "HỌ VÀ TÊN";
            cl3.ColumnWidth = 40.0;
            Microsoft.Office.Interop.Excel.Range cl4 = oSheet.get_Range("C3", "C3");
            cl4.Value2 = "NGÀY SINH";
            cl4.ColumnWidth = 15.0;
            Microsoft.Office.Interop.Excel.Range cl5 = oSheet.get_Range("D3", "D3");
            cl5.Value2 = "GIỚI TÍNH";
            cl5.ColumnWidth = 25.0;
            Microsoft.Office.Interop.Excel.Range cl6 = oSheet.get_Range("E3", "E3");
            cl6.Value2 = "ĐỊA CHỈ";
            cl6.ColumnWidth = 15.0;
            //Microsoft.Office.Interop.Excel.Range cl6_1 = oSheet.get_Range("F4", "F1000");
            //cl6_1.Columns.NumberFormat = "dd/mm/yyyy";
            Microsoft.Office.Interop.Excel.Range cl7 = oSheet.get_Range("F3", "F3");
            cl7.Value2 = "ĐIỆN THOẠI";
            cl7.ColumnWidth = 15.0;

            Microsoft.Office.Interop.Excel.Range cl8 = oSheet.get_Range("G3", "G3");
            cl8.Value2 = "MAIL";
            cl8.ColumnWidth = 25.0;

            Microsoft.Office.Interop.Excel.Range cl9 = oSheet.get_Range("H3", "H3");
            cl9.Value2 = "TÊN LỚP";
            cl9.ColumnWidth = 10;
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
                arr[r, 0] = dr["masinhvien"];
                arr[r, 1] = dr["hoten"];
                arr[r, 2] = dr["ngaysinh"] != DBNull.Value
                            ? Convert.ToDateTime(dr["ngaysinh"]).ToString("dd/MM/yyyy")
                            : ""; // Định dạng ngày
                arr[r, 3] = dr["gioitinh"];
                arr[r, 4] = dr["diachi"];
                arr[r, 5] = "'" + dr["dienthoai"].ToString(); // Giữ số 0 đầu tiên
                arr[r, 6] = dr["mail"];
                arr[r, 7] = dr["tenlop"];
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
            string sql = "SELECT sv.masinhvien, sv.hoten, sv.ngaysinh, sv.gioitinh, sv.diachi, sv.dienthoai,sv.mail, lh.tenlop \r\n FROM sinhvien sv \r\nJOIN lop lh ON sv.malop = lh.malop;";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();

            ExportExcel(tb, "DSSV");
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
        //        xls.Application Excel = new xls.Application(); // Tạo một ứng dụng Excel mới
        //        xls.Workbook workbook = Excel.Workbooks.Open(filename);
        //        //đọc dữ liệu từng sheet của excel
        //        foreach (xls.Worksheet wsheet in Excel.Worksheets)
        //        {
        //            int i = 2;  //để đọc từng dòng của sheet bắt đầu từ dòng số 2
        //            while (true)
        //            {
        //                // Lấy dữ liệu từng ô, kiểm tra nếu null thì chuyển thành chuỗi rỗng
        //                string masinhvien = wsheet.Cells[i, 1]?.Value?.ToString() ?? "";
        //                string hoten = wsheet.Cells[i, 2]?.Value?.ToString() ?? "";

        //                DateTime ngaysinh;
        //                if (!DateTime.TryParse(wsheet.Cells[i, 3]?.Value?.ToString(), out ngaysinh))
        //                {
        //                    ngaysinh = DateTime.MinValue;
        //                }

        //                string gioitinh = wsheet.Cells[i, 4]?.Value?.ToString() ?? "";
        //                string diachi = wsheet.Cells[i, 5]?.Value?.ToString() ?? "";
        //                string dienthoai = wsheet.Cells[i, 6]?.Value?.ToString() ?? "";
        //                string mail = wsheet.Cells[i, 7]?.Value?.ToString() ?? "";
        //                string malop = wsheet.Cells[i, 8]?.Value?.ToString() ?? "";


        //                // Kiểm tra nếu dòng rỗng thì thoát vòng lặp
        //                if (string.IsNullOrWhiteSpace(masinhvien) &&
        //                    string.IsNullOrWhiteSpace(hoten))
        //                {
        //                    break;
        //                }

        //                if (checktrungma(masinhvien)) {
        //                    return;
        //                }

        //                //connect
        //                OpenConnection();
        //                //command
        //                string sql = "insert into sinhvien values (@masinhvien, @hoten, @ngaysinh, @gioitinh, @diachi, @dienthoai,@mail, @malop)";
        //                SqlCommand cmd = new SqlCommand(sql, con);
        //                cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
        //                cmd.Parameters.AddWithValue("@hoten", hoten);
        //                cmd.Parameters.AddWithValue("@ngaysinh", ngaysinh);
        //                cmd.Parameters.AddWithValue("@gioitinh", gioitinh);
        //                cmd.Parameters.AddWithValue("@diachi", diachi);
        //                cmd.Parameters.AddWithValue("@dienthoai", dienthoai);
        //                cmd.Parameters.AddWithValue("@mail", mail);
        //                cmd.Parameters.AddWithValue("@malop", malop);

        //                cmd.ExecuteNonQuery();
        //                //closecon
        //                CloseConnection();

        //                i++;
        //            }
        //        }
        //        load_table();
        //        MessageBox.Show("Nhập dữ liệu từ Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    }
        //    else
        //    {
        //        MessageBox.Show("Chưa chọn file");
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
                        string masinhvien = wsheet.Cells[i, 1]?.Value?.ToString() ?? "";
                        string hoten = wsheet.Cells[i, 2]?.Value?.ToString() ?? "";
                        DateTime ngaysinh;
                        if (!DateTime.TryParse(wsheet.Cells[i, 3]?.Value?.ToString(), out ngaysinh))
                        {
                            ngaysinh = DateTime.MinValue;
                        }
                        string gioitinh = wsheet.Cells[i, 4]?.Value?.ToString() ?? "";
                        string diachi = wsheet.Cells[i, 5]?.Value?.ToString() ?? "";
                        string dienthoai = wsheet.Cells[i, 6]?.Value?.ToString() ?? "";
                        string mail = wsheet.Cells[i, 7]?.Value?.ToString() ?? "";
                        string malop = wsheet.Cells[i, 8]?.Value?.ToString() ?? "";

                        // Kiểm tra nếu dòng rỗng thì thoát vòng lặp
                        if (string.IsNullOrWhiteSpace(masinhvien) && string.IsNullOrWhiteSpace(hoten))
                        {
                            break;
                        }

                        // Kiểm tra mã sinh viên đã tồn tại
                        if (checktrungma(masinhvien))
                        {
                            MessageBox.Show($"Mã sinh viên '{masinhvien}' đã tồn tại! Bỏ qua dòng {i}.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            i++;
                            continue;
                        }

                        // Kết nối database
                        OpenConnection();

                        // Tạo câu lệnh SQL
                        string sql = "INSERT INTO sinhvien (masinhvien, hoten, ngaysinh, gioitinh, diachi, dienthoai, mail, malop) " +
                                     "VALUES (@masinhvien, @hoten, @ngaysinh, @gioitinh, @diachi, @dienthoai, @mail, @malop)";
                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
                        cmd.Parameters.AddWithValue("@hoten", hoten);
                        cmd.Parameters.AddWithValue("@ngaysinh", ngaysinh);
                        cmd.Parameters.AddWithValue("@gioitinh", gioitinh);
                        cmd.Parameters.AddWithValue("@diachi", diachi);
                        cmd.Parameters.AddWithValue("@dienthoai", dienthoai);
                        cmd.Parameters.AddWithValue("@mail", mail);
                        cmd.Parameters.AddWithValue("@malop", malop);

                        // Thực thi lệnh SQL
                        cmd.ExecuteNonQuery();

                        // Đóng kết nối
                        CloseConnection();

                        i++; // Chuyển sang dòng tiếp theo
                    }
                }

                // Đóng workbook và ứng dụng Excel
                workbook.Close();
                Excel.Quit();

                // Tải lại dữ liệu
                load_table();

                // Thông báo thành công
                MessageBox.Show("Nhập dữ liệu từ Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Chưa chọn file", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_nhapexcel_Click(object sender, EventArgs e)
        {
            ReadExcel();
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_2(object sender, EventArgs e)
        {

        }

        private void txtdienthoai_KeyPress(object sender, KeyPressEventArgs e)
        {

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

