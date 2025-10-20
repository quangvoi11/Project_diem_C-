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

namespace diem
{
    public partial class taikhoan: UserControl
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

        public taikhoan()
        {
            InitializeComponent();
            load_table();
        }

        public bool check_duplicate(string taikhoan)
        {
            //connect
            OpenConnection();
            //command
            string sql = "select count(*) from taikhoan where taikhoan = @taikhoan";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@taikhoan", taikhoan);
            int count = (int)cmd.ExecuteScalar();
            //closeconnect
            CloseConnection();
            //check
            if (count > 0)
            {
                MessageBox.Show("Tài khoản đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }
        public void load_table()
        {
            //connect
            OpenConnection();
            //command 
            string sql = "select taikhoan, matkhau, quyen, trangthai from taikhoan";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();

            // Thêm cột STT vào DataTable(nếu chưa có)
            if (!tb.Columns.Contains("STT"))
            {
                tb.Columns.Add("STT", typeof(int));
            }

            // Gán số thứ tự vào DataTable
            for (int i = 0; i < tb.Rows.Count; i++)
            {
                tb.Rows[i]["STT"] = i + 1;
            }

            //datagridview
            dataGridView1.DataSource = tb;
            dataGridView1.Refresh();
        }

        private void txt_timkiem_Enter(object sender, EventArgs e)
        {
            if (txt_timkiem.Text == "Nhập để tìm kiếm")
            {
                txt_timkiem.Text = "";
                txt_timkiem.ForeColor = Color.Black;
            }
        }

        private void txt_timkiem_Leave(object sender, EventArgs e)
        {
            if (txt_timkiem.Text == "")
            {
                txt_timkiem.Text = "Nhập để tìm kiếm";
                txt_timkiem.ForeColor = Color.Gray;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0) txt_taikhoan.Enabled = false;
            txt_taikhoan.Text = dataGridView1.Rows[i].Cells["taikhoan2"].Value.ToString();
            txt_matkhau.Text = dataGridView1.Rows[i].Cells["matkhau"].Value.ToString();
            cbo_quyen.Text = dataGridView1.Rows[i].Cells["quyen"].Value.ToString();
            object trangThaiValue = dataGridView1.Rows[i].Cells["trangthai"].Value;
            if (trangThaiValue != null && trangThaiValue.ToString() == "ACTIVE")
            {
                rdo_trangthai.Checked = true;
                rdo_trangthai2.Checked = false;
            }
            else
            {
                rdo_trangthai.Checked = false;
                rdo_trangthai2.Checked = true;
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            //var
            string taikhoan = txt_taikhoan.Text;
            string matkhau = txt_matkhau.Text;
            string quyen = cbo_quyen.SelectedItem == null ? "" : cbo_quyen.SelectedItem.ToString();
            string trangthai = rdo_trangthai.Checked ? "ACTIVE" : "INACTIVE";
            if (string.IsNullOrEmpty(taikhoan) ||
                string.IsNullOrEmpty(matkhau) ||
                string.IsNullOrEmpty(quyen) ||
                string.IsNullOrEmpty(trangthai))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (check_duplicate(taikhoan))
            {
                txt_taikhoan.Focus();
                return;
            }
            //connect
            OpenConnection();
            //command
            string sql = "insert into taikhoan(taikhoan, matkhau, quyen, trangthai) values (@taikhoan, @matkhau, @quyen, @trangthai)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@taikhoan", taikhoan);
            cmd.Parameters.AddWithValue("@matkhau", matkhau);
            cmd.Parameters.AddWithValue("@quyen", quyen);
            cmd.Parameters.AddWithValue("@trangthai", trangthai);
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
                string taikhoan = txt_taikhoan.Text;
                string matkhau = txt_matkhau.Text;
                string quyen = cbo_quyen.SelectedItem == null ? "" : cbo_quyen.SelectedItem.ToString();
                string trangthai = rdo_trangthai.Checked ? "ACTIVE" : "INACTIVE";
                if (string.IsNullOrEmpty(taikhoan) ||
                    string.IsNullOrEmpty(matkhau) ||
                    string.IsNullOrEmpty(quyen) ||
                    string.IsNullOrEmpty(trangthai))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //connect
                OpenConnection();
                //command
                string sql = "update taikhoan set matkhau = @matkhau, quyen = @quyen, trangthai = @trangthai where taikhoan = @taikhoan";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@matkhau", matkhau);
                cmd.Parameters.AddWithValue("@quyen", quyen);
                cmd.Parameters.AddWithValue("@trangthai", trangthai);
                cmd.Parameters.AddWithValue("@taikhoan", taikhoan);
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
                    string taikhoan = dataGridView1.SelectedRows[0].Cells["taikhoan2"].Value.ToString();
                    //connect
                    OpenConnection();
                    //command
                    string sql = "delete from taikhoan where taikhoan = @taikhoan";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@taikhoan", taikhoan);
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
            txt_taikhoan.Focus();
            txt_taikhoan.Enabled = true;
            txt_taikhoan.Text = "";
            txt_matkhau.Text = "";
            cbo_quyen.Text = "---Chọn---";
            rdo_trangthai.Checked = true;
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            //var
            string tk = txt_timkiem.Text.Trim();
            if (tk == "Nhập để tìm kiếm") tk = "";
            //connect
            OpenConnection();
            //command
            string sql = "SELECT taikhoan, matkhau, quyen, trangthai FROM taikhoan " +
                     "WHERE taikhoan LIKE @tk " +
                     "OR quyen LIKE @tk " +
                     "OR trangthai LIKE @tk";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@tk", "%" + tk + "%");
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();

            // Thêm cột STT vào DataTable(nếu chưa có)
            if (!tb.Columns.Contains("STT"))
            {
                tb.Columns.Add("STT", typeof(int));
            }

            // Gán số thứ tự vào DataTable
            for (int i = 0; i < tb.Rows.Count; i++)
            {
                tb.Rows[i]["STT"] = i + 1;
            }

            //datagridview
            dataGridView1.DataSource = tb;
            dataGridView1.Refresh();
        }

        private void btn_xuatexcel_Click(object sender, EventArgs e)
        {
            //connect
            OpenConnection();
            //command //hien bang sinh vien va ten lop
            string sql = "select taikhoan, matkhau, quyen, trangthai from taikhoan";
            SqlCommand cmd = new SqlCommand(sql, con);
            //adapter
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //table
            DataTable tb = new DataTable();
            da.Fill(tb);
            //closecon
            CloseConnection();

            ExportExcel(tb, "DSTK");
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

            // 🟢 Tạo tiêu đề chính
            Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "D1");
            head.MergeCells = true;
            head.Value2 = "DANH SÁCH TÀI KHOẢN";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = 18;
            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

            // 🟢 Tạo tiêu đề cột
            string[] headers = { "TÀI KHOẢN", "MẬT KHẨU", "QUYỀN", "TRẠNG THÀI"};
            string[] columns = { "A", "B", "C", "D" };

            for (int i = 0; i < headers.Length; i++)
            {
                Microsoft.Office.Interop.Excel.Range cl = oSheet.get_Range(columns[i] + "3", columns[i] + "3");
                cl.Value2 = headers[i];
                cl.ColumnWidth = 20;
                cl.Font.Bold = true;
                cl.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            }

            // 🟢 Chuyển dữ liệu từ DataTable vào mảng đối tượng
            object[,] arr = new object[tb.Rows.Count, 4]; // Đúng với số cột tiêu đề

            for (int r = 0; r < tb.Rows.Count; r++)
            {
                DataRow dr = tb.Rows[r];
                arr[r, 0] = dr["taikhoan"];
                arr[r, 1] = dr["matkhau"];
                arr[r, 2] = dr["quyen"];
                arr[r, 3] = dr["trangthai"];
            }

            // 🟢 Thiết lập vùng điền dữ liệu
            int rowStart = 4;
            int columnStart = 1;
            int rowEnd = rowStart + tb.Rows.Count - 1;
            int columnEnd = 4;

            // Ô bắt đầu và kết thúc điền dữ liệu
            Microsoft.Office.Interop.Excel.Range c1 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowStart, columnStart];
            Microsoft.Office.Interop.Excel.Range c2 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowEnd, columnEnd];
            Microsoft.Office.Interop.Excel.Range range = oSheet.get_Range(c1, c2);

            //Điền dữ liệu vào vùng đã thiết lập
            range.Value2 = arr;

            // 🟢 Kẻ viền bảng
            range.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

            // Căn giữa tiêu đề
            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "D3");
            rowHead.Interior.ColorIndex = 15;
            rowHead.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
        }
    }
}
