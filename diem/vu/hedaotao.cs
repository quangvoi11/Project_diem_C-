using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using xls = Microsoft.Office.Interop.Excel;

namespace diem.vu
{
    public partial class hedaotao : UserControl
    {
        private SqlConnection con = quanlydiem.con;
        private void OpenConnec()
        {
            if (con.State == ConnectionState.Closed)
                con.Open();
        }
        private void CloseConnec()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
        private void loadtable()
        {
            OpenConnec();
            string sql = @"  
              select mahedaotao , tenhedaotao from hedaotao
";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);
            dataGridView1.DataSource = tb;
            CloseConnec();

        }
        public hedaotao()
        {
            InitializeComponent();
            loadtable();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        public bool CheckTrungMa(string mahedaotao)
        {
            try
            {
                OpenConnec();
                string sql = "SELECT COUNT(*) FROM hedaotao WHERE mahedaotao = @mahedaotao";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@mahedaotao", mahedaotao);

                int count = (int)cmd.ExecuteScalar(); // Kiểm tra số lượng mã trùng
                CloseConnec();

                if (count > 0)
                {
                    MessageBox.Show("Mã Hệ Đào Tạo Đã Tồn Tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return true; // Trả về true nếu mã đã tồn tại
                }

                return false; // Mã chưa tồn tại, có thể thêm
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kiểm tra mã: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }



        void btn_them_Click(object sender, EventArgs e)
        {
            string mahedaotao = txt_mahedaotao.Text;
            string tenhedaotao = txttenhedaotao.Text;
            if (string.IsNullOrWhiteSpace(mahedaotao) ||
               string.IsNullOrWhiteSpace(tenhedaotao))
            {
                MessageBox.Show("Không Được Để Trống Các Trường ");
                return; // Thêm return để ngăn chặn tiếp tục thực thi
            }

            CheckTrungMa(mahedaotao);
                
            
            OpenConnec();
            string sql = "insert into hedaotao values(@mahedaotao,@tenhedaotao)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@mahedaotao", mahedaotao);
            cmd.Parameters.AddWithValue("@tenhedaotao", tenhedaotao);
            cmd.ExecuteNonQuery();
            CloseConnec();
            MessageBox.Show("Thêm Thành Công !");
            loadtable();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0) txt_mahedaotao.Enabled = false;
            txt_mahedaotao.Text = dataGridView1.Rows[i].Cells["mahedaotao"].Value.ToString();
            txttenhedaotao.Text = dataGridView1.Rows[i].Cells["tenhedaotao"].Value.ToString();

        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            //var
            string makhoahoc = txt_mahedaotao.Text;
            string tenkhoahoc = txttenhedaotao.Text;

            if (string.IsNullOrEmpty(makhoahoc) ||
                string.IsNullOrEmpty(tenkhoahoc))

            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //connect
            OpenConnec();
            //command
            string sql = "update hedaotao set tenhedaotao = @tenhedaotao where mahedaotao = @mahedaotao";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@mahedaotao", makhoahoc);
            cmd.Parameters.AddWithValue("@tenhedaotao", tenkhoahoc);

            cmd.ExecuteNonQuery();
            //closecon
            CloseConnec();
            //messbox
            MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            loadtable();
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                        "Bạn có chắc chắn muốn xóa lớp và sinh viên , các dữ liệu liên quan không?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );
                OpenConnec();


                if (result == DialogResult.Yes)
                {
                    try
                    {
                        OpenConnec();

                        
                        string mahedaotao = dataGridView1.SelectedRows[0].Cells["mahedaotao"].Value.ToString();
                        // Xóa du lieu sinh vien co khoa ngoai tham chieu toi thang lop co malop tuong ung
                        string sqlDeleteSinhVien = "DELETE FROM sinhvien WHERE malop IN (SELECT malop FROM lop WHERE mahedaotao = @mahedaotao)";
                        using (SqlCommand cmd0 = new SqlCommand(sqlDeleteSinhVien, con))
                        {
                            cmd0.Parameters.AddWithValue("@mahedaotao", mahedaotao);
                            cmd0.ExecuteNonQuery();
                        }

                        // Xóa lop co malop tuong ung co mahedaotao
                        string sqlDeleteLop = "DELETE FROM lop WHERE mahedaotao = @mahedaotao";
                        using (SqlCommand cmd1 = new SqlCommand(sqlDeleteLop, con))
                        {
                            cmd1.Parameters.AddWithValue("@mahedaotao", mahedaotao);
                            cmd1.ExecuteNonQuery();
                        }

                        // Xóa hệ đào tạo
                        string sqlDeleteHeDaoTao = "DELETE FROM hedaotao WHERE mahedaotao = @mahedaotao";
                        using (SqlCommand cmd2 = new SqlCommand(sqlDeleteHeDaoTao, con))
                        {
                            cmd2.Parameters.AddWithValue("@mahedaotao", mahedaotao);
                            cmd2.ExecuteNonQuery();
                        }

                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Tải lại dữ liệu trong bảng
                        loadtable();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        CloseConnec(); // Đảm bảo kết nối luôn được đóng
                    }
                }

                else
                {
                    MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btn_trang_Click(object sender, EventArgs e)
        {
            txt_mahedaotao.Text = "";
            txttenhedaotao.Text = "";
            txt_mahedaotao.Focus();
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắn chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            {
                //var
                string tk = txt_timkiem.Text.Trim();
                string tk2 = txt_timkiem2.Text.Trim();
                //connect
                OpenConnec();
                //command
                string sql = "SELECT * FROM hedaotao " +
                         "WHERE mahedaotao LIKE @tk " +
                         "AND tenhedaotao LIKE @tk2";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@tk", "%" + tk + "%");
                cmd.Parameters.AddWithValue("@tk2", "%" + tk2 + "%");
                //adapter
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                //table
                DataTable tb = new DataTable();
                da.Fill(tb);
                //closecon
                CloseConnec(); ;
                //datagridview
                dataGridView1.DataSource = tb;
                dataGridView1.Refresh();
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
            Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "G1");
            head.MergeCells = true;
            head.Value2 = "THỐNG KÊ DANH SÁCH HỆ ĐÀO TẠO";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = "18";
            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            // Tạo tiêu đề cột 
            //Microsoft.Office.Interop.Excel.Range cl1 = oSheet.get_Range("A3", "A3");
            //cl1.Value2 = "STT";
            //cl1.ColumnWidth = 7.5;
            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("A3", "A3");
            cl2.Value2 = "MÃ HỆ ĐÀO TẠO";
            cl2.ColumnWidth = 25.0;
            Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("B3", "B3");
            cl3.Value2 = "TÊN HỆ ĐÀO TẠO";
            cl3.ColumnWidth = 40.0;
            //Microsoft.Office.Interop.Excel.Range cl4 = oSheet.get_Range("C3", "C3");
            //cl4.Value2 = "TÊN NGÀNH";
            //cl4.ColumnWidth = 15.0;
            //Microsoft.Office.Interop.Excel.Range cl5 = oSheet.get_Range("D3", "D3");
            //cl5.Value2 = "TÊN KHÓA HỌC";
            //cl5.ColumnWidth = 25.0;
            //Microsoft.Office.Interop.Excel.Range cl6 = oSheet.get_Range("E3", "E3");
            //cl6.Value2 = "TÊN HỆ ĐÀO TẠO";
            //cl6.ColumnWidth = 15.0;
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
                arr[r, 0] = dr["mahedaotao"];

                arr[r, 1] = dr["tenhedaotao"];
               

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
        private void btn_nhapexcel_Click(object sender, EventArgs e)
        {
           ReadExcel(); 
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
        //                string mahedaotao = wsheet.Cells[i, 1]?.Value?.ToString() ?? "";
        //                string tenhedaotao = wsheet.Cells[i, 2]?.Value?.ToString() ?? "";




        //                // Kiểm tra nếu dòng rỗng thì thoát vòng lặp
        //                if (string.IsNullOrWhiteSpace(mahedaotao) &&
        //                    string.IsNullOrWhiteSpace(tenhedaotao))
        //                {
        //                    break;
        //                }
        //                CheckTrungMa(mahedaotao);
        //                //connect
        //                OpenConnec(); 
        //                //command
        //                string sql = "insert into hedaotao values (@mahedaotao, @tenhedaotao)";
        //                SqlCommand cmd = new SqlCommand(sql, con);
        //                cmd.Parameters.AddWithValue("@mahedaotao", mahedaotao);
        //                cmd.Parameters.AddWithValue("@tenhedaotao", tenhedaotao);
        //                cmd.ExecuteNonQuery();
        //                //closecon
        //                CloseConnec(); ;

        //                i++;
        //            }
        //        }
        //        loadtable(); ;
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
                xls.Application Excel = new xls.Application(); // Tạo một ứng dụng Excel mới
                xls.Workbook workbook = Excel.Workbooks.Open(filename);

                // Đọc dữ liệu từng sheet của Excel
                foreach (xls.Worksheet wsheet in Excel.Worksheets)
                {
                    int i = 2;  // Đọc từng dòng của sheet bắt đầu từ dòng số 2
                    while (true)
                    {
                        string mahedaotao = wsheet.Cells[i, 1]?.Value?.ToString() ?? "";
                        string tenhedaotao = wsheet.Cells[i, 2]?.Value?.ToString() ?? "";

                        // Kiểm tra nếu dòng rỗng thì thoát vòng lặp
                        if (string.IsNullOrWhiteSpace(mahedaotao) &&
                            string.IsNullOrWhiteSpace(tenhedaotao))
                        {
                            break;
                        }


                        if (CheckTrungMa(mahedaotao))
                        {
                            MessageBox.Show($"Mã hệ đào tạo '{mahedaotao}' đã tồn tại! Bỏ qua dòng này.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            try
                            {
                                OpenConnec();
                                string sql = "INSERT INTO hedaotao VALUES (@mahedaotao, @tenhedaotao)";
                                using (SqlCommand cmd = new SqlCommand(sql, con))
                                {
                                    cmd.Parameters.AddWithValue("@mahedaotao", mahedaotao);
                                    cmd.Parameters.AddWithValue("@tenhedaotao", tenhedaotao);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Lỗi khi thêm dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            finally
                            {
                                CloseConnec();
                            }
                        }

                        i++;
                    }
                }

                loadtable();
                MessageBox.Show("Nhập dữ liệu từ Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Chưa chọn file", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void btn_xuatexcel_Click(object sender, EventArgs e)
        {

            //connect
            OpenConnec();
            //command //hien bang sinh vien va ten lop
            string sql = "select * from hedaotao";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnec();

            ExportExcel(tb, "DSHDT");
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txt_timkiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_timkiem2_TextChanged(object sender, EventArgs e)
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
    

