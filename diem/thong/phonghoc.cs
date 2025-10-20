using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using xls = Microsoft.Office.Interop.Excel;

namespace diem.thong
{
    public partial class phonghoc : UserControl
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
        public phonghoc()
        {
            InitializeComponent();
            load_table();
        }
        public bool check_duplicate(string maphonghoc)
        {
            //connect
            OpenConnection();
            //command
            string sql = "select count(*) from phonghoc where maphonghoc = @maphonghoc";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@maphonghoc", maphonghoc);
            int count = (int)cmd.ExecuteScalar();
            //closeconnect
            CloseConnection();
            //check
            if (count > 0)
            {
                MessageBox.Show("Mã phòng học đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }
        public void load_table()
        {
            //connect
            OpenConnection();
            //command 
            string sql = "select * from phonghoc";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();
            //datagridview
            dgvphonghoc.DataSource = tb;
            dgvphonghoc.Refresh();
        }
        private void txt_maphonghoc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("chi duoc nhap so!");

            }
        }
        private void txt_soluong_KeyPress(object sender, KeyPressEventArgs e)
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
        private void txt_timkiem_Leave(object sender, EventArgs e)
        {
            if (txt_timkiem.Text == "")
            {
                txt_timkiem.Text = "Nhập mã";
                txt_timkiem.ForeColor = Color.Gray;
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

        private void txt_timkiem2_Leave(object sender, EventArgs e)
        {
            if (txt_timkiem2.Text == "")
            {
                txt_timkiem2.Text = "Nhập tên";
                txt_timkiem2.ForeColor = Color.Gray;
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
        
        private void dgvphonghoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0) txt_maphonghoc.Enabled = false;
            txt_maphonghoc.Text = dgvphonghoc.Rows[i].Cells["maphonghoc"].Value.ToString();
            txt_tenphonghoc.Text = dgvphonghoc.Rows[i].Cells["tenphong"].Value.ToString();
            txt_soluong.Text = dgvphonghoc.Rows[i].Cells["soluongchongoi"].Value.ToString();
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ TextBox
            string maphonghoc = txt_maphonghoc.Text;
            string tenphong = txt_tenphonghoc.Text;
            string soluongText = txt_soluong.Text;
            // Kiểm tra nhập đầy đủ thông tin
            if (string.IsNullOrEmpty(maphonghoc) ||
                string.IsNullOrEmpty(tenphong) ||
                string.IsNullOrEmpty(soluongText))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Kiểm tra trùng lặp mã phòng học
            if (check_duplicate(maphonghoc))
            {
                MessageBox.Show("Mã phòng học đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_maphonghoc.Focus();
                return;
            }           
            // Chuyển đổi soluong sang kiểu số nguyên (tránh lỗi nhập sai)
            if (!int.TryParse(soluongText, out int soluong))
            {
                MessageBox.Show("Số lượng chỗ ngồi phải là số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Mở kết nối CSDL
            OpenConnection();

            // Câu lệnh SQL INSERT (chỉ định rõ tên cột)
            string sql = "INSERT INTO phonghoc (maphonghoc, tenphong, soluongchongoi) VALUES (@maphonghoc, @tenphong, @soluongchongoi)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@maphonghoc", maphonghoc);
            cmd.Parameters.AddWithValue("@tenphong", tenphong);
            cmd.Parameters.AddWithValue("@soluongchongoi", soluong);

            // Thực thi câu lệnh và kiểm tra số dòng bị ảnh hưởng
            int rowsAffected = cmd.ExecuteNonQuery();

            // Đóng kết nối CSDL
            CloseConnection();

            // Kiểm tra xem có dòng nào được thêm không
            if (rowsAffected > 0)
            {
                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load_table(); // Cập nhật lại dữ liệu trên bảng
            }
            else
            {
                MessageBox.Show("Thêm thất bại! Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (dgvphonghoc.SelectedRows.Count > 0) // Kiểm tra xem có dòng nào được chọn không
            {
                // Lấy dữ liệu từ TextBox
                DataGridViewRow selectedRow = dgvphonghoc.SelectedRows[0];

                // Lấy giá trị của cột "maphonghoc" từ hàng được chọn (chỉnh sửa nếu tên cột khác)
                string maphonghoc = selectedRow.Cells["maphonghoc"].Value?.ToString();

                if (string.IsNullOrEmpty(maphonghoc))
                {
                    MessageBox.Show("Không thể xác định mã phòng học!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string tenphong = txt_tenphonghoc.Text;
                string soluongText = txt_soluong.Text;

                // Kiểm tra dữ liệu nhập có đầy đủ không
                if (
                    string.IsNullOrEmpty(tenphong) ||
                    string.IsNullOrEmpty(soluongText))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Chuyển đổi soluong sang kiểu số nguyên (tránh lỗi nhập sai)
                if (!int.TryParse(soluongText, out int soluong))
                {
                    MessageBox.Show("Số lượng chỗ ngồi phải là số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Mở kết nối CSDL
                OpenConnection();

                // Câu lệnh SQL UPDATE (cập nhật dữ liệu theo maphonghoc)
                string sql = "UPDATE phonghoc SET tenphong = @tenphong, soluongchongoi = @soluongchongoi WHERE maphonghoc = @maphonghoc";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@maphonghoc", maphonghoc);
                cmd.Parameters.AddWithValue("@tenphong", tenphong);
                cmd.Parameters.AddWithValue("@soluongchongoi", soluong);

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
                    MessageBox.Show("Không tìm thấy phòng học với mã này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (dgvphonghoc.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string maphonghoc = dgvphonghoc.SelectedRows[0].Cells["maphonghoc"].Value.ToString();
                    //connect
                    OpenConnection();
                    //command
                    string sql = "delete from phonghoc where maphonghoc = @maphonghoc";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@maphonghoc", maphonghoc);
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
            txt_maphonghoc.Focus();
            txt_maphonghoc.Enabled = true;
            txt_maphonghoc.Text = "";
            txt_tenphonghoc.Text = "";
            txt_soluong.Text = "";
            load_table();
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
            string sql = "SELECT * FROM phonghoc " +
                     "WHERE maphonghoc LIKE @tk " +
                     "AND tenphong LIKE @tk2";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@tk", "%" + tk + "%");
            cmd.Parameters.AddWithValue("@tk2", "%" + tk2 + "%");
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();
            //datagridview
            dgvphonghoc.DataSource = tb;
            dgvphonghoc.Refresh();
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
                            string maphonghoc = wsheet.Cells[i, 1]?.Value?.ToString()?.Trim() ?? "";
                            string tenphong = wsheet.Cells[i, 2]?.Value?.ToString()?.Trim() ?? "";
                            string soluongchongoi = wsheet.Cells[i, 3]?.Value?.ToString()?.Trim() ?? "";
                            if (string.IsNullOrWhiteSpace(maphonghoc) && string.IsNullOrWhiteSpace(tenphong) && string.IsNullOrWhiteSpace(soluongchongoi))
                            {
                                break; // Dừng khi gặp dòng trống
                            }
                            // Kiểm tra mã học kỳ đã tồn tại chưa
                            string checkSql = "SELECT COUNT(*) FROM phonghoc WHERE maphonghoc = @maphonghoc";
                            using (SqlCommand checkCmd = new SqlCommand(checkSql, con))
                            {
                                checkCmd.Parameters.AddWithValue("@maphonghoc", maphonghoc);
                                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                                if (count > 0)
                                {
                                    MessageBox.Show($"Mã phòng học '{maphonghoc}' đã tồn tại! Bỏ qua dòng {i}.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else
                                {
                                    // Chèn dữ liệu nếu không trùng
                                    string insertSql = "INSERT INTO phonghoc (maphonghoc, tenphong, soluongchongoi) VALUES (@maphonghoc, @tenphong, @soluongchongoi)";
                                    using (SqlCommand insertCmd = new SqlCommand(insertSql, con))
                                    {
                                        insertCmd.Parameters.AddWithValue("@maphonghoc", maphonghoc);
                                        insertCmd.Parameters.AddWithValue("@tenphong", tenphong); 
                                        insertCmd.Parameters.AddWithValue("@soluongchongoi", soluongchongoi);
                                        insertCmd.ExecuteNonQuery();
                                    }
                                }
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
            Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "C1");
            head.MergeCells = true;
            head.Value2 = "DANH SÁCH PHÒNG HỌC";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = "30";
            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            // Tạo tiêu đề cột 
            Microsoft.Office.Interop.Excel.Range cl1 = oSheet.get_Range("A3", "A3");
            cl1.Value2 = "MÃ PHÒNG HỌC ";
            cl1.ColumnWidth = 40;

            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("B3", "B3");
            cl2.Value2 = "TÊN PHÒNG HỌC ";
            cl2.ColumnWidth = 40.0;

            Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("C3", "C3");
            cl2.Value2 = "SÔ LƯỢNG CHỖ NGỒI";
            cl2.ColumnWidth = 40.0;

            // Sửa tiêu đề hàng 3
            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "C3");
            rowHead.Font.Bold = true;
            rowHead.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;
            rowHead.Interior.ColorIndex = 15;
            rowHead.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

            // Tạo mảng đối tượng để lưu dữ toàn bồ dữ liệu trong DataTable,
            // vì dữ liệu được được gán vào các Cell trong Excel phải thông qua object thuần.
            //Chuyển dữ liệu từ DataTable vào mảng đối tượng
            object[,] arr = new object[tb.Rows.Count, 8]; // 8 cột thay vì tb.Columns.Count

            for (int r = 0; r < tb.Rows.Count; r++)
            {
                DataRow dr = tb.Rows[r];
                //arr[r, 0] = r + 1; // STT
                arr[r, 0] = dr["maphonghoc"];
                arr[r, 1] = dr["tenphong"];
                arr[r, 2] = dr["soluongchongoi"];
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
            string sql =
            "SELECT * FROM phonghoc";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();

            ExportExcel(tb, "DSPH");
        }

        private void btn_nhapexcel_Click(object sender, EventArgs e)
        {
            ReadExcel();
        }

        
    }
}
