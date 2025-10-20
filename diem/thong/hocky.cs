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
    public partial class hocky : UserControl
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
        
        public hocky()
        {
            InitializeComponent();
            load_table();
        }
        public bool check_duplicate(string mahocky)
        {
            //connect
            OpenConnection();
            //command
            string sql = "select count(*) from hocky where mahocky = @mahocky";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@mahocky", mahocky);
            int count = (int)cmd.ExecuteScalar();
            //closeconnect
            CloseConnection();
            //check
            if (count > 0)
            {
                MessageBox.Show("Mã học kỳ đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }
        public void load_table()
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
            //datagridview
            dataGridView1.DataSource = tb;
            dataGridView1.Refresh();
        }
        private void txt_mahocky_KeyPress(object sender, KeyPressEventArgs e)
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
        
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0) txt_mahocky.Enabled = false;
            txt_mahocky.Text = dataGridView1.Rows[i].Cells["mahocky"].Value.ToString();
            txt_tenhocky.Text = dataGridView1.Rows[i].Cells["tenhocky"].Value.ToString();
        }
        private void btn_them_Click(object sender, EventArgs e)
        {
            string mahocky = txt_mahocky.Text;
            string tenhocky = txt_tenhocky.Text;
            
            if (string.IsNullOrEmpty(mahocky) ||
                string.IsNullOrEmpty(tenhocky) )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (check_duplicate(mahocky))
            {
                txt_mahocky.Focus();
                return;
            }
            
            //connect
            OpenConnection();
            //command
            string sql = "insert into hocky values (@mahocky, @tenhocky)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@mahocky", mahocky);
            cmd.Parameters.AddWithValue("@tenhocky", tenhocky);
            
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
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                // Lấy giá trị của cột "maphonghoc" từ hàng được chọn (chỉnh sửa nếu tên cột khác)
                string mahocky = selectedRow.Cells["mahocky"].Value?.ToString();

                if (string.IsNullOrEmpty(mahocky))
                {
                    MessageBox.Show("Không thể xác định mã học kỳ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string tenhocky = txt_tenhocky.Text;

                if (
                    string.IsNullOrEmpty(tenhocky))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //connect
                OpenConnection();
                //command
                string sql = "update hocky set tenhocky = @tenhocky where mahocky = @mahocky";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@mahocky", mahocky);
                cmd.Parameters.AddWithValue("@tenhocky", tenhocky);
                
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
                    string mahocky = dataGridView1.SelectedRows[0].Cells["mahocky"].Value.ToString();
                    //connect
                    OpenConnection();
                    //command
                    string sql = "delete from hocky where mahocky = @mahocky";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@mahocky", mahocky);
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
            txt_mahocky.Focus();
            txt_mahocky.Enabled = true;
            txt_mahocky.Text = "";
            txt_tenhocky.Text = "";
            load_table();
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            string tk = txt_timkiem.Text.Trim();
            string tk2 = txt_timkiem2.Text.Trim();
            //connect
            OpenConnection();
            //command
            string sql = "SELECT * FROM hocky " +
                     "WHERE mahocky LIKE @tk " +
                     "AND tenhocky LIKE @tk2";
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
            dataGridView1.DataSource = tb;
            dataGridView1.Refresh();
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắn chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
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
                            string mahocky = wsheet.Cells[i, 1]?.Value?.ToString()?.Trim() ?? "";
                            string tenhocky = wsheet.Cells[i, 2]?.Value?.ToString()?.Trim() ?? "";

                            if (string.IsNullOrWhiteSpace(mahocky) && string.IsNullOrWhiteSpace(tenhocky))
                            {
                                break; // Dừng khi gặp dòng trống
                            }

                            // Kiểm tra mã học kỳ đã tồn tại chưa
                            string checkSql = "SELECT COUNT(*) FROM hocky WHERE mahocky = @mahocky";
                            using (SqlCommand checkCmd = new SqlCommand(checkSql, con))
                            {
                                checkCmd.Parameters.AddWithValue("@mahocky", mahocky);
                                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                                if (count > 0)
                                {
                                    MessageBox.Show($"Mã học kỳ '{mahocky}' đã tồn tại! Bỏ qua dòng {i}.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else
                                {
                                    // Chèn dữ liệu nếu không trùng
                                    string insertSql = "INSERT INTO hocky (mahocky, tenhocky) VALUES (@mahocky, @tenhocky)";
                                    using (SqlCommand insertCmd = new SqlCommand(insertSql, con))
                                    {
                                        insertCmd.Parameters.AddWithValue("@mahocky", mahocky);
                                        insertCmd.Parameters.AddWithValue("@tenhocky", tenhocky);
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
            Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "B1");
            head.MergeCells = true;
            head.Value2 = "DANH SÁCH HỌC KỲ";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = "25";
            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            // Tạo tiêu đề cột 
            Microsoft.Office.Interop.Excel.Range cl1 = oSheet.get_Range("A3", "A3");
            cl1.Value2 = "MÃ HỌC KỲ";
            cl1.ColumnWidth = 40;

            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("B3", "B3");
            cl2.Value2 = "TÊN HỌC KỲ";
            cl2.ColumnWidth = 40.0;

            
            // Sửa tiêu đề hàng 3
            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "B3");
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
                arr[r, 0] = dr["mahocky"];
                arr[r, 1] = dr["tenhocky"];
                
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
            "SELECT * FROM hocky";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();

            ExportExcel(tb, "DSHK");
        }

        private void btn_nhapexcel_Click(object sender, EventArgs e)
        {
            ReadExcel();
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
