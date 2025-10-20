using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using xls = Microsoft.Office.Interop.Excel;
using Excel = Microsoft.Office.Interop.Excel;
using ExcelDataTable = Microsoft.Office.Interop.Excel.DataTable;
using DataTable = System.Data.DataTable;

namespace diem.hai
{
    public partial class giangvien : UserControl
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
        public giangvien()
        {
            InitializeComponent();
            load_table();
            LoadMakhoa();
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
                xls.Application Excel = new xls.Application(); // Tạo một ứng dụng Excel mới
                xls.Workbook workbook = Excel.Workbooks.Open(filename);
                //đọc dữ liệu từng sheet của excel
                foreach (xls.Worksheet wsheet in Excel.Worksheets)
                {
                    int i = 2;  //để đọc từng dòng của sheet bắt đầu từ dòng số 2
                    while (true)
                    {
                        // Lấy dữ liệu từng ô, kiểm tra nếu null thì chuyển thành chuỗi rỗng
                        string magiangvien = wsheet.Cells[i, 1]?.Value?.ToString() ?? "";
                        string hoten = wsheet.Cells[i, 2]?.Value?.ToString() ?? "";

                        DateTime ngaysinh;
                        if (!DateTime.TryParse(wsheet.Cells[i, 3]?.Value?.ToString(), out ngaysinh))
                        {
                            ngaysinh = DateTime.MinValue;
                        }

                        string gioitinh = wsheet.Cells[i, 4]?.Value?.ToString() ?? "";
                        string diachi = wsheet.Cells[i, 5]?.Value?.ToString() ?? "";
                        string dienthoai = wsheet.Cells[i, 6]?.Value?.ToString() ?? "";

                        string mail = wsheet.Cells[i, 7].Value?.ToString().Trim() ?? "";
                        string makhoa = wsheet.Cells[i, 8]?.Value?.ToString() ?? "";
                        // Kiểm tra nếu dòng rỗng thì thoát vòng lặp
                        if (string.IsNullOrWhiteSpace(magiangvien) &&
                            string.IsNullOrWhiteSpace(hoten))
                        {
                            break;
                        }
                        if (check_trungmagv(magiangvien))
                        {
                            txt_magv.Focus();
                            return;
                        }
                        //connect
                        OpenConnection();
                        //command
                        string sql = "insert into giangvien values (@magiangvien, @hoten, @ngaysinh, @gioitinh, @diachi,@dienthoai, @mail, @makhoa)";
                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@magiangvien", magiangvien);
                        cmd.Parameters.AddWithValue("@hoten", hoten);
                        cmd.Parameters.AddWithValue("@ngaysinh", ngaysinh);
                        cmd.Parameters.AddWithValue("@gioitinh", gioitinh);
                        cmd.Parameters.AddWithValue("@diachi", diachi);
                        cmd.Parameters.AddWithValue("@dienthoai", dienthoai);
                        cmd.Parameters.AddWithValue("@mail", mail);
                        cmd.Parameters.AddWithValue("@makhoa", makhoa);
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
        public bool check_trungmagv(string magiangvien)
        {
            //connect
            OpenConnection();
            //command
            String sql = "select count(*) from giangvien where magiangvien = @magiangvien";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@magiangvien", magiangvien);
            int count = (int)cmd.ExecuteScalar();
            //closeconnect
            CloseConnection();
            //check
            if (count > 0)
            {
                MessageBox.Show("Mã giảng viên đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;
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

            cbx_makhoatk.DataSource = tb;
            cbx_makhoatk.DisplayMember = "tenkhoa";
            cbx_makhoatk.ValueMember = "makhoa";
        }
        public void load_table()
        {
            //connect
            OpenConnection();
            //command 
            String sql = "Select * from giangvien";

            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();


            dataGrvGiangvien.DataSource = tb;
            dataGrvGiangvien.Refresh();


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

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắn chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                System.Windows.Forms.Application.Exit();
        }

        private bool kiemtraemail(String email)
        {
            return Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

        }
        private bool checksdt(String sdt)
        {
            string pattern = @"^(?:\+84|0)(3[2-9]|5[2689]|7[0-9]|8[1-9]|9[0-9])[0-9]{7}$";
            return Regex.IsMatch(sdt, pattern);
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            String mgv = txt_magv.Text.Trim();
            String ht = txt_hoten.Text.Trim();
            DateTime ngs = datetimengs.Value;
            String gt = cbxgioitinh.SelectedItem.ToString();
            String dt = txtdienthoai.Text.Trim();
            String dc = txt_diachi.Text.Trim();
            String email = txtemail.Text.Trim();
            String mk = cbxmakhoa.SelectedValue.ToString();

            if (string.IsNullOrEmpty(mgv) ||
               string.IsNullOrEmpty(ht) ||
               ngs == DateTime.MinValue || 
               string.IsNullOrEmpty(gt) ||
               string.IsNullOrEmpty(dt) ||
               string.IsNullOrEmpty(email) ||
               string.IsNullOrEmpty(mk))

            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (check_trungmagv(mgv))
            {
                txt_magv.Focus();
                return;
            }

            if (!checksdt(dt))
            {
                MessageBox.Show("Số điện thoại không hợp lệ! Vui lòng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtdienthoai.Focus();
                return;
            }


            if (!kiemtraemail(email))
            {
                MessageBox.Show("Email không hợp lệ! Vui lòng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtemail.Focus();
                return;
            }
            //connect
            OpenConnection();
            //command
            string sql = "Insert into giangvien values (@magiangvien, @hoten, @ngaysinh, @gioitinh, @diachi, @dienthoai, @email, @makhoa)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@magiangvien",mgv);
            cmd.Parameters.AddWithValue("@hoten",ht);
            cmd.Parameters.AddWithValue("@ngaysinh",ngs);
            cmd.Parameters.AddWithValue("@gioitinh",gt);
            cmd.Parameters.AddWithValue("@diachi",dc);
            cmd.Parameters.AddWithValue("@dienthoai",dt);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@makhoa", mk);

            cmd.ExecuteNonQuery();
            //closecon
            CloseConnection();
           
            MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            load_table();

        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (dataGrvGiangvien.SelectedRows.Count > 0)
            {
                String mgv = txt_magv.Text.Trim();
                String ht = txt_hoten.Text.Trim();
                DateTime ngs = datetimengs.Value;
                String gt = cbxgioitinh.SelectedItem.ToString();
                String dt = txtdienthoai.Text.Trim();
                String dc = txt_diachi.Text.Trim();
                String email = txtemail.Text.Trim();
                String mk = cbxmakhoa.SelectedValue.ToString();

                if (string.IsNullOrEmpty(mgv) ||
                   string.IsNullOrEmpty(ht) ||
                   ngs == DateTime.MinValue ||
                   string.IsNullOrEmpty(gt) ||
                   string.IsNullOrEmpty(dt) ||
                   string.IsNullOrEmpty(email) ||
                   string.IsNullOrEmpty(mk))

                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //connect
                OpenConnection();
                //command
                string sql = "Update giangvien set hoten = @hoten ,ngaysinh = @ngaysinh, gioitinh = @gioitinh, diachi = @diachi , dienthoai = @dienthoai ," +
                    "mail = @mail, makhoa = @makhoa where magiangvien = @magiangvien";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@magiangvien",mgv);
                cmd.Parameters.AddWithValue("@hoten",ht);
                cmd.Parameters.AddWithValue("@ngaysinh",ngs);
                cmd.Parameters.AddWithValue("@gioitinh",gt);
                cmd.Parameters.AddWithValue("@diachi",dc);
                cmd.Parameters.AddWithValue("@dienthoai",dt);
                cmd.Parameters.AddWithValue("@mail", email);
                cmd.Parameters.AddWithValue("@makhoa",mk);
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
            if (dataGrvGiangvien.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string mgv = dataGrvGiangvien.SelectedRows[0].Cells["magiangvien"].Value.ToString();
                    //connect
                    OpenConnection();
                    //command
                    string sql = "delete from giangvien where magiangvien = @magiangvien";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@magiangvien", mgv);
                    cmd.ExecuteNonQuery();
                    //closeconnect
                    CloseConnection();
                    //mess
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    load_table();
                }
            }
        }

        private void btn_trang_Click(object sender, EventArgs e)
        {
            txt_magv.Text = "";
            txt_hoten.Text = "";
            cbxgioitinh.SelectedIndex = 0;
            txt_diachi.Text = "";
            txtdienthoai.Text = "";
            txtemail.Text = "";
            cbxmakhoa.SelectedIndex = 0;
        }

        private void dataGrvGiangvien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGrvGiangvien.Rows.Count)
            {
                int i = e.RowIndex;

                txt_magv.Text = dataGrvGiangvien.Rows[i].Cells[0].Value?.ToString() ?? "";
                txt_hoten.Text = dataGrvGiangvien.Rows[i].Cells[1].Value?.ToString() ?? "";
                datetimengs.Value = DateTime.Parse(dataGrvGiangvien.Rows[i].Cells[2].Value.ToString());
                cbxgioitinh.Text = dataGrvGiangvien.Rows[i].Cells[3].Value.ToString() ?? "";
                txt_diachi.Text = dataGrvGiangvien.Rows[i].Cells[4].Value?.ToString() ?? "";
                txtdienthoai.Text = dataGrvGiangvien.Rows[i].Cells[5].Value?.ToString() ?? "";
                txtemail.Text = dataGrvGiangvien.Rows[i].Cells[6].Value?.ToString() ?? "";
                cbxmakhoa.SelectedValue = dataGrvGiangvien.Rows[i].Cells[7].Value ?? "";
            }
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            String mgv = txt_timkiem.Text.Trim();
            String ht = txt_timkiem2.Text.Trim();
            String mk;
            if (cbx_makhoatk.SelectedValue == null)

                mk = "";
            else
                mk = cbx_makhoatk.SelectedValue.ToString();

            OpenConnection();
            string sql = "SELECT gv.* FROM giangvien gv join khoa k on gv.makhoa = k.makhoa" +
                " WHERE magiangvien LIKE @mgv AND hoten LIKE @ht AND gv.makhoa LIKE @mk";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@mgv", "%" + mgv + "%");
            cmd.Parameters.AddWithValue("@ht", "%" + ht + "%");
            cmd.Parameters.AddWithValue("@mk", "%" + mk + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);
            CloseConnection();

            // Hiển thị dữ liệu lên DataGridView
            dataGrvGiangvien.DataSource = tb;
            dataGrvGiangvien.Refresh();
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
            head.Value2 = "THỐNG KÊ GIẢNG VIÊN";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = "18";
            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            // Tạo tiêu đề cột 
            Microsoft.Office.Interop.Excel.Range cl1 = oSheet.get_Range("A3", "A3");
            cl1.Value2 = "MÃ GIẢNG VIÊN ";
            cl1.ColumnWidth = 12.5;
            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("B3", "B3");
            cl2.Value2 = "HỌ VÀ TÊN ";

            cl2.ColumnWidth = 25.0;
            Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("C3", "C3");
            cl3.Value2 = "NGÀY SINH";
            Microsoft.Office.Interop.Excel.Range cl3_1 = oSheet.get_Range("C4", "C1000");
            cl3_1.Columns.NumberFormat = "dd/mm/yyyy";
            cl3.ColumnWidth = 15.0;

            Microsoft.Office.Interop.Excel.Range cl4 = oSheet.get_Range("D3", "D3");
            cl4.Value2 = "GIỚI TÍNH";
            cl4.ColumnWidth = 15.0;
            Microsoft.Office.Interop.Excel.Range cl5 = oSheet.get_Range("E3", "E3");
            cl5.Value2 = "ĐỊA CHỈ";
            cl5.ColumnWidth = 25.0;

            Microsoft.Office.Interop.Excel.Range cl6 = oSheet.get_Range("F3", "F3");
            cl6.Value2 = "SỐ ĐIỆN THOẠI";
            cl6.ColumnWidth = 30.0;

            Microsoft.Office.Interop.Excel.Range cl7 = oSheet.get_Range("G3", "G3");
            cl7.Value2 = "EMAIL";
            cl7.ColumnWidth = 25.0;

            Microsoft.Office.Interop.Excel.Range cl8 = oSheet.get_Range("H3", "H3");
            cl8.Value2 = "MÃ KHOA";
            cl8.ColumnWidth = 10;

            //Microsoft.Office.Interop.Excel.Range cl6 = oSheet.get_Range("F3", "F3");
            //cl6.Value2 = "NGÀY THI";
            //cl6.ColumnWidth = 15.0;
            //Microsoft.Office.Interop.Excel.Range cl6_1 = oSheet.get_Range("F4", "F1000");
            //cl6_1.Columns.NumberFormat = "dd/mm/yyyy";


            //Microsoft.Office.Interop.Excel.Range cl7 = oSheet.get_Range("G3", "G3");
            //cl7.Value2 = "ĐIỂM";
            //cl7.ColumnWidth = 10;
            //Microsoft.Office.Interop.Excel.Range cl8 = oSheet.get_Range("H3", "H3");
            //cl8.Value2 = "GHI CHÚ";
            //cl8.ColumnWidth = 15.0;
            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "H3");
            rowHead.Font.Bold = true;
            // Kẻ viền
            rowHead.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;
            // Thiết lập màu nền
            rowHead.Interior.ColorIndex = 15;
            rowHead.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            // Tạo mảng đối tượng để lưu dữ toàn bồ dữ liệu trong DataTable,

            // vì dữ liệu được được gán vào các Cell trong Excel phải thông qua object thuần.
            object[,] arr = new object[tb.Rows.Count, tb.Columns.Count];
            //Chuyển dữ liệu từ DataTable vào mảng đối tượng
            for (int r = 0; r < tb.Rows.Count; r++)
            {
                DataRow dr = tb.Rows[r];
                for (int c = 0; c < tb.Columns.Count; c++)

                {
                    arr[r, c] = dr[c];
                }
            }
            //Thiết lập vùng điền dữ liệu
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
            try
            {
               
                OpenConnection();
               
                string sql = "SELECT * FROM giangvien";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                   DataTable dataTable = new DataTable();
                    da.Fill(dataTable);

                    // Xuất dữ liệu sang Excel
                    ExportExcel(dataTable, "Danh sách giảng viên");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btn_nhapexcel_Click(object sender, EventArgs e)
        {
          ReadExcel();
        }       



    }
}
