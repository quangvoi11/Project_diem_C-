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
using xls = Microsoft.Office.Interop.Excel;

namespace diem.thong
{
    public partial class phancong : UserControl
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
        public phancong()
        {
            InitializeComponent();
            
            load_table();
            //load_combompc();
            load_combogv();
            load_combomh();
            load_combohk();
            load_combophoc();
            txt_mapc.Enabled = false;
        }
        public void load_table()
        {
            //connect
            OpenConnection();
            //command 
            string sql = "select phancong.*, giangvien.hoten, monhoc.tenmonhoc, hocky.tenhocky, phonghoc.tenphong \r\n                " +
                "from phancong\r\n                " +
                "join giangvien on phancong.magiangvien = giangvien.magiangvien\r\n                " +
                "join monhoc on phancong.mamonhoc = monhoc.mamonhoc\r\n                " +
                "join hocky on phancong.mahocky = hocky.mahocky\r\n                " +
                "join phonghoc on phancong.maphonghoc = phonghoc.maphonghoc\r\n" +
                "where hocky.tenhocky like N'%1%' or hocky.tenhocky like N'%2%' ";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();
            //datagridview
            dgvphancong.DataSource = tb;
        }
        //public void load_combompc()
        //{
        //    OpenConnection();
        //    string sql = "select * from phancong";
        //    SqlCommand cmd = new SqlCommand(sql, con);
        //    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
        //    DataTable dt = new DataTable();
        //    adapter.Fill(dt);
        //    cmd.Dispose();
        //    con.Close();

        //    // Thêm dòng mặc định vào DataTable
        //    DataRow r = dt.NewRow();
        //    r["maphancong"] = DBNull.Value;  // Giá trị mặc định
        //    dt.Rows.InsertAt(r, 0); // Chèn vào đầu danh sách

        //    // Gán DataTable cho ComboBox
        //    cbosrmpc.DataSource = dt;
        //    cbosrmpc.DisplayMember = "maphancong";  // Hiển thị tên lớp
        //    cbosrmpc.ValueMember = "maphancong";  // Giá trị thực sự của ComboBox
        //}

        public void load_combogv()
        {
            OpenConnection();
            string sql = "select * from giangvien";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            cmd.Dispose();
            con.Close();

            // Thêm dòng mặc định vào DataTable
            DataRow r = dt.NewRow();
            r["magiangvien"] = DBNull.Value;  // Giá trị mặc định
            r["hoten"] = "--Giảng viên--";  // Hiển thị trong ComboBox
            dt.Rows.InsertAt(r, 0); // Chèn vào đầu danh sách

            // Gán DataTable cho ComboBox
            cbogv.DataSource = dt;
            cbogv.DisplayMember = "hoten";  // Hiển thị tên lớp
            cbogv.ValueMember = "magiangvien";  // Giá trị thực sự của ComboBox

            // Gán DataTable cho ComboBox
            cbosrgv.DataSource = dt;
            cbosrgv.DisplayMember = "hoten";  // Hiển thị tên lớp
            cbosrgv.ValueMember = "magiangvien";  // Giá trị thực sự của ComboBox
        }
        public void load_combomh()
        {
            OpenConnection();
            string sql = "select * from monhoc";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            cmd.Dispose();
            con.Close();

            // Thêm dòng mặc định vào DataTable
            DataRow r = dt.NewRow();
            r["mamonhoc"] = DBNull.Value;  // Giá trị mặc định
            r["tenmonhoc"] = "--Môn học--";  // Hiển thị trong ComboBox
            dt.Rows.InsertAt(r, 0); // Chèn vào đầu danh sách

            // Gán DataTable cho ComboBox
            cbomh.DataSource = dt;
            cbomh.DisplayMember = "tenmonhoc";  // Hiển thị tên lớp
            cbomh.ValueMember = "mamonhoc";  // Giá trị thực sự của ComboBox

        }
        public void load_combohk()
        {
            OpenConnection();
            string sql = "select * from hocky";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            cmd.Dispose();
            con.Close();

            // Thêm dòng mặc định vào DataTable
            DataRow r = dt.NewRow();
            r["mahocky"] = DBNull.Value;  // Giá trị mặc định
            r["tenhocky"] = "--Học kỳ--";  // Hiển thị trong ComboBox
            dt.Rows.InsertAt(r, 0); // Chèn vào đầu danh sách

            // Gán DataTable cho ComboBox
            cbohk.DataSource = dt;
            cbohk.DisplayMember = "tenhocky";  // Hiển thị tên lớp
            cbohk.ValueMember = "mahocky";  // Giá trị thực sự của ComboBox

        }
        public void load_combophoc()
        {
            OpenConnection();
            string sql = "select * from phonghoc";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            cmd.Dispose();
            con.Close();

            // Thêm dòng mặc định vào DataTable
            DataRow r = dt.NewRow();
            r["maphonghoc"] = DBNull.Value;  // Giá trị mặc định
            r["tenphong"] = "--Phòng học--";  // Hiển thị trong ComboBox
            dt.Rows.InsertAt(r, 0); // Chèn vào đầu danh sách

            // Gán DataTable cho ComboBox
            cbophoc.DataSource = dt;
            cbophoc.DisplayMember = "tenphong";  // Hiển thị tên lớp
            cbophoc.ValueMember = "maphonghoc";  // Giá trị thực sự của ComboBox

            cbosrph.DataSource = dt;
            cbosrph.DisplayMember = "tenphong";  // Hiển thị tên lớp
            cbosrph.ValueMember = "maphonghoc";  // Giá trị thực sự của ComboBox
        }
        private void txt_mapc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("chi duoc nhap so!");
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

        private bool KiemTraTrungPhongVaGV(string magiangvien, string maphonghoc, string mahocky)
        {
            OpenConnection();
            string sql = "SELECT COUNT(*) FROM phancong WHERE maphonghoc = @maphonghoc AND mahocky = @mahocky AND magiangvien <> @magiangvien";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@maphonghoc", maphonghoc);
            cmd.Parameters.AddWithValue("@magiangvien", magiangvien);
            cmd.Parameters.AddWithValue("@mahocky", mahocky);

            int count = (int)cmd.ExecuteScalar();
            CloseConnection();

            if (count > 0)
            {
                MessageBox.Show("Phòng đã có giáo viên khác quản lý trong học kỳ này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void dgvphancong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0 && i < dgvphancong.Rows.Count)
            {
                txt_mapc.Enabled = false;
                txt_mapc.Text = dgvphancong.Rows[i].Cells["maphancong"]?.Value?.ToString() ?? "";
                cbogv.SelectedValue = dgvphancong.Rows[i].Cells["magiangvien"]?.Value?.ToString() ?? "";
                cbomh.SelectedValue = dgvphancong.Rows[i].Cells["mamonhoc"]?.Value?.ToString() ?? "";
                cbohk.SelectedValue = dgvphancong.Rows[i].Cells["mahocky"]?.Value?.ToString() ?? "";
                cbophoc.SelectedValue = dgvphancong.Rows[i].Cells["maphonghoc"]?.Value?.ToString() ?? "";
            }
        }
        private void btn_them_Click(object sender, EventArgs e)
        {
            txt_mapc.Enabled=false; 
            string magiangvien = cbogv.SelectedValue.ToString();
            string mamonhoc = cbomh.SelectedValue.ToString();
            string mahocky = cbohk.SelectedValue.ToString();
            string maphonghoc = cbophoc.SelectedValue.ToString();
            if (
                string.IsNullOrEmpty(magiangvien) ||
                string.IsNullOrEmpty(mamonhoc) ||
                string.IsNullOrEmpty(mahocky) ||
                string.IsNullOrEmpty(maphonghoc))
            {
                MessageBox.Show("Vui lòng nhập mã phân công và chọn đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraTrungPhongVaGV(magiangvien, maphonghoc, mahocky))
            {
                return; // Không cho thêm
            }
            // Mở kết nối CSDL
            OpenConnection();

            // Câu lệnh SQL INSERT (chỉ định rõ tên cột)
            string sql = "INSERT INTO phancong ( magiangvien, mamonhoc, mahocky, maphonghoc) VALUES (@magiangvien, @mamonhoc, @mahocky, @maphonghoc)";
            SqlCommand cmd = new SqlCommand(sql, con);
            //cmd.Parameters.AddWithValue("@maphancong", maphancong);
            cmd.Parameters.AddWithValue("@magiangvien", magiangvien);
            cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
            cmd.Parameters.AddWithValue("@mahocky", mahocky);
            cmd.Parameters.AddWithValue("@maphonghoc", maphonghoc);

            // Thực thi câu lệnh SQL
            int rowsAffected = cmd.ExecuteNonQuery();

            // Đóng kết nối CSDL
            CloseConnection();

            // Kiểm tra kết quả và hiển thị thông báo
            if (rowsAffected > 0)
            {
                MessageBox.Show("Thêm phân công thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load_table(); // Cập nhật lại danh sách phân công
            }
            else
            {
                MessageBox.Show("Thêm thất bại! Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (dgvphancong.SelectedRows.Count > 0) // Kiểm tra xem có dòng nào được chọn không
            {
                // Lấy dữ liệu từ TextBox
                DataGridViewRow selectedRow = dgvphancong.SelectedRows[0];

                // Lấy giá trị của cột "maphonghoc" từ hàng được chọn (chỉnh sửa nếu tên cột khác)
                string maphancong = selectedRow.Cells["maphancong"].Value?.ToString();
                string magiangvien = cbogv.SelectedValue.ToString();
                string mamonhoc = cbomh.SelectedValue.ToString();
                string mahocky = cbohk.SelectedValue.ToString();
                string maphonghoc = cbophoc.SelectedValue.ToString();
                if (!KiemTraTrungPhongVaGV(magiangvien, maphonghoc, mahocky))
                {
                    return; // Không cho thêm
                }
                if (string.IsNullOrEmpty(maphancong))
                {
                    MessageBox.Show("Không thể xác định mã phòng học!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                if (
                    string.IsNullOrEmpty(magiangvien) ||
                    string.IsNullOrEmpty(mamonhoc) ||
                    string.IsNullOrEmpty(mahocky) ||
                    string.IsNullOrEmpty(maphonghoc))
                {
                    MessageBox.Show("Vui lòng nhập và chọn đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Mở kết nối CSDL
                OpenConnection();

                // Câu lệnh SQL UPDATE (cập nhật dữ liệu theo maphonghoc)
                string sql = "UPDATE phancong SET magiangvien = @magiangvien, mamonhoc = @mamonhoc, mahocky = @mahocky, maphonghoc = @maphonghoc WHERE maphancong = @maphancong";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@maphancong", maphancong);
                cmd.Parameters.AddWithValue("@magiangvien", magiangvien);
                cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
                cmd.Parameters.AddWithValue("@mahocky", mahocky);
                cmd.Parameters.AddWithValue("@maphonghoc", maphonghoc);

                // Thực thi câu lệnh và kiểm tra số dòng bị ảnh hưởng
                int rowsAffected = cmd.ExecuteNonQuery();

                // Đóng kết nối CSDL
                CloseConnection();

                // Kiểm tra xem có bản ghi nào được cập nhật không
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    load_table(); // Cập nhật lại dữ liệu trên bảng
                }
                else
                {
                    MessageBox.Show("Không tìm thấy phân công với mã này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (dgvphancong.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string maphancong = dgvphancong.SelectedRows[0].Cells["maphancong"].Value.ToString();
                    //connect
                    OpenConnection();
                    //command
                    string sql = "delete from phancong where maphancong = @maphancong";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@maphancong", maphancong);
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
            load_table();
            txt_mapc.Text = "";
            //cbosrmpc.SelectedIndex = -1;
            cbosrgv.SelectedIndex = -1;
            cbosrph.SelectedIndex = -1;
            cbogv.SelectedIndex = -1;
            cbohk.SelectedIndex = -1;
            cbomh.SelectedIndex = -1;
            cbophoc.SelectedIndex = -1;
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắn chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            //string mpc = cbosrmpc.SelectedValue?.ToString() ?? "";
            string mgv = cbosrgv.SelectedValue?.ToString() ?? "";
            string mph = cbosrph.SelectedValue?.ToString() ?? "";

            try
            {
                OpenConnection();

                string sql = @"SELECT phancong.*, giangvien.hoten, monhoc.tenmonhoc, hocky.tenhocky, phonghoc.tenphong
                FROM phancong
                JOIN giangvien ON phancong.magiangvien = giangvien.magiangvien
                JOIN monhoc ON phancong.mamonhoc = monhoc.mamonhoc
                JOIN hocky ON phancong.mahocky = hocky.mahocky
                JOIN phonghoc ON phancong.maphonghoc = phonghoc.maphonghoc
                WHERE 1 = 1
                ";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                //if (!string.IsNullOrEmpty(mpc))
                //{
                //    sql += " AND maphancong = @mpc";
                //    cmd.Parameters.AddWithValue("@mpc", Convert.ToInt32(mpc));
                //}
                if (!string.IsNullOrEmpty(mgv))
                {
                    sql += " AND giangvien.magiangvien = @mgv";
                    cmd.Parameters.AddWithValue("@mgv", Convert.ToInt32(mgv));
                }
                if (!string.IsNullOrEmpty(mph))
                {
                    sql += " AND phonghoc.maphonghoc = @mph";
                    cmd.Parameters.AddWithValue("@mph", Convert.ToInt32(mph));
                }

                cmd.CommandText = sql;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tb = new DataTable();
                da.Fill(tb);
                CloseConnection();

                if (tb.Rows.Count > 0)
                {
                    dgvphancong.DataSource = tb;
                    dgvphancong.Refresh();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvphancong.DataSource = null;
                    load_table();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                CloseConnection();
            }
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
                xls.Application Excel = new xls.Application();
                xls.Workbook workbook = Excel.Workbooks.Open(filename);

                try
                {
                    OpenConnection(); // Mở kết nối một lần duy nhất để tối ưu hiệu suất

                    foreach (xls.Worksheet wsheet in Excel.Worksheets)
                    {
                        int i = 1;  // Bắt đầu từ dòng 2 để bỏ qua tiêu đề
                        while (true)
                        {
                            
                            string magiangvien = wsheet.Cells[i, 2]?.Value?.ToString()?.Trim() ?? "";
                            string mamonhoc = wsheet.Cells[i, 3]?.Value?.ToString()?.Trim() ?? "";
                            string mahocky = wsheet.Cells[i, 4]?.Value?.ToString()?.Trim() ?? "";
                            string maphonghoc = wsheet.Cells[i, 5]?.Value?.ToString()?.Trim() ?? "";

                            if ( string.IsNullOrWhiteSpace(magiangvien) && string.IsNullOrWhiteSpace(mamonhoc) && string.IsNullOrWhiteSpace(mahocky) && string.IsNullOrWhiteSpace(maphonghoc))
                            {
                                break; // Dừng khi gặp dòng trống
                            }

                            // Kiểm tra mã học kỳ đã tồn tại chưa
                            string insertSql = "INSERT INTO phancong (magiangvien, mamonhoc, mahocky, maphonghoc) VALUES (@magiangvien, @mamonhoc, @mahocky, @maphonghoc)";
                            using (SqlCommand insertCmd = new SqlCommand(insertSql, con))
                            {
                                insertCmd.Parameters.AddWithValue("@magiangvien", magiangvien);
                                insertCmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
                                insertCmd.Parameters.AddWithValue("@mahocky", mahocky);
                                insertCmd.Parameters.AddWithValue("@maphonghoc", maphonghoc);

                                insertCmd.ExecuteNonQuery();
                            }
                            i++;
                        }
                    }

                    load_table(); // Cập nhật dữ liệu trên DataGridView
                    MessageBox.Show("Nhập dữ liệu từ Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi nhập dữ liệu từ Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    CloseConnection(); // Đóng kết nối sau khi hoàn thành
                    workbook.Close(false);
                    Excel.Quit();
                }
            }
            else
            {
                MessageBox.Show("Chưa chọn file", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
            Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "E1");
            head.MergeCells = true;
            head.Value2 = "DANH SÁCH PHÂN CÔNG";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = "25";
            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            // Tạo tiêu đề cột 
            Microsoft.Office.Interop.Excel.Range cl1 = oSheet.get_Range("A3", "A3");
            cl1.Value2 = "MÃ PHÂN CÔNG";
            cl1.ColumnWidth = 40;

            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("B3", "B3");
            cl2.Value2 = "MÃ GIẢNG VIÊN";
            cl2.ColumnWidth = 40.0;

            Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("C3", "C3");
            cl3.Value2 = "MÃ MÔN HỌC";
            cl3.ColumnWidth = 40.0;

            Microsoft.Office.Interop.Excel.Range cl4 = oSheet.get_Range("D3", "D3");
            cl4.Value2 = "MÃ HỌC KỲ";
            cl4.ColumnWidth = 40.0;

            Microsoft.Office.Interop.Excel.Range cl5 = oSheet.get_Range("E3", "E3");
            cl5.Value2 = "MÃ PHÒNG HỌC";
            cl5.ColumnWidth = 40.0;

            // Sửa tiêu đề hàng 3
            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "E3");
            rowHead.Font.Bold = true;
            rowHead.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;
            rowHead.Interior.ColorIndex = 15;
            rowHead.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

            string[] columnNames = { "MÃ PHÂN CÔNG", "TÊN GIẢNG VIÊN", "TÊN MÔN HỌC", "TÊN HỌC KỲ", "TÊN PHÒNG HỌC" };
            // Tạo mảng đối tượng để lưu dữ toàn bồ dữ liệu trong DataTable,
            // vì dữ liệu được được gán vào các Cell trong Excel phải thông qua object thuần.
            //Chuyển dữ liệu từ DataTable vào mảng đối tượng
            object[,] arr = new object[tb.Rows.Count, 8]; // 8 cột thay vì tb.Columns.Count

            for (int r = 0; r < tb.Rows.Count; r++)
            {
                DataRow dr = tb.Rows[r];
                //arr[r, 0] = r + 1; // STT
                arr[r, 0] = dr["maphancong"];
                arr[r, 1] = dr["hoten"];
                arr[r, 2] = dr["tenmonhoc"];
                arr[r, 3] = dr["tenhocky"];
                arr[r, 4] = dr["tenphong"];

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
            OpenConnection();
            //command //hien bang sinh vien va ten lop
            string sql = @"
            SELECT 
                pc.maphancong, 
                gv.hoten , 
                mh.tenmonhoc, 
                hk.tenhocky, 
                ph.tenphong
            FROM phancong pc
            JOIN giangvien gv ON pc.magiangvien = gv.magiangvien
            JOIN monhoc mh ON pc.mamonhoc = mh.mamonhoc
            JOIN hocky hk ON pc.mahocky = hk.mahocky
            JOIN phonghoc ph ON pc.maphonghoc = ph.maphonghoc";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();
            
            ExportExcel(tb, "DSPC");
        }

        private void btn_nhapexcel_Click(object sender, EventArgs e)
        {
            ReadExcel();
        }
    }
}
