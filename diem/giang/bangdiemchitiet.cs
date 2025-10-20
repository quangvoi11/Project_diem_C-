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
    public partial class bangdiemchitiet: UserControl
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

        public bangdiemchitiet()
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
             "    bd.diemgiuaky, " +
             "    bd.diemketthuc, " +
             "    bd.diemtongket, " +
             "    bd.diemchu, " +
             "    bd.lanthi " +
             "FROM bangdiem bd " +
             "JOIN sinhvien sv ON bd.masinhvien = sv.masinhvien " +
             "JOIN lop l ON sv.malop = l.malop " +
             "JOIN hocky hk ON bd.mahocky = hk.mahocky " +
             "JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc " +
             "JOIN tinchi tc ON  mh.matinchi = tc.matinchi " +
             "WHERE bd.diemtongket IS NOT NULL " +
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

        private double ConvertDiemHe4(double diemHe10)
        {
            return (diemHe10 / 10) * 4;
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            if (cbo_sinhvien.SelectedIndex <= 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy mã sinh viên từ ComboBox (kiểm tra tránh lỗi null)
            string masinhvien = cbo_sinhvien.Text;
            if (string.IsNullOrEmpty(masinhvien))
            {
                MessageBox.Show("Dữ liệu sinh viên không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Mở kết nối CSDL
                OpenConnection();

                // Truy vấn điểm trung bình hệ 10 của sinh viên
                string sql1 = "SELECT AVG(diemtongket) AS diemTB FROM bangdiem WHERE masinhvien = @masinhvien";
                using (SqlCommand cmd1 = new SqlCommand(sql1, con))
                {
                    cmd1.Parameters.AddWithValue("@masinhvien", masinhvien);
                    object result = cmd1.ExecuteScalar(); // Lấy giá trị duy nhất từ truy vấn

                    if (result != null && result != DBNull.Value)
                    {
                        double diemHe10 = Convert.ToDouble(result);
                        double diemHe4 = ConvertDiemHe4(diemHe10);

                        // Hiển thị lên TextBox
                        txt_diemhe10.Text = diemHe10.ToString("0.00");
                        txt_diemhe4.Text = diemHe4.ToString("0.00");
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy điểm cho sinh viên này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txt_diemhe10.Text = "";
                        txt_diemhe4.Text = "";
                    }
                }

                // Truy vấn danh sách điểm của sinh viên
                string sql2 = "SELECT " +
                             "    l.tenlop, " +
                             "    hk.tenhocky, " +
                             "    sv.hoten, " +
                             "    mh.tenmonhoc, " +
                             "    tc.sotinchi, " +
                             "    bd.diemchuyencan, " +
                             "    bd.diemgiuaky, " +
                             "    bd.diemketthuc, " +
                             "    bd.diemtongket, " +
                             "    bd.diemchu, " +
                             "    bd.masinhvien, " +
                             "    bd.lanthi " +
                             "FROM bangdiem bd " +
                             "JOIN sinhvien sv ON bd.masinhvien = sv.masinhvien " +
                             "JOIN lop l ON sv.malop = l.malop " +
                             "JOIN hocky hk ON bd.mahocky = hk.mahocky " +
                             "JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc " +
                             "JOIN tinchi tc ON mh.matinchi = tc.matinchi " +
                             "WHERE sv.masinhvien = @masinhvien";
                // Lấy giá trị từ ComboBox nếu có
                string malop = cbo_lop.SelectedValue?.ToString();
                string mahocky = cbo_hocky.SelectedValue?.ToString();
                string mamonhoc = cbo_monhoc.SelectedValue?.ToString();

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@masinhvien", masinhvien)
                };

                if (!string.IsNullOrEmpty(malop))
                {
                    sql2 += " AND l.malop = @malop";
                    parameters.Add(new SqlParameter("@malop", malop));
                }
                if (!string.IsNullOrEmpty(mahocky))
                {
                    sql2 += " AND hk.mahocky = @mahocky";
                    parameters.Add(new SqlParameter("@mahocky", mahocky));
                }
                if (!string.IsNullOrEmpty(mamonhoc))
                {
                    sql2 += " AND mh.mamonhoc = @mamonhoc";
                    parameters.Add(new SqlParameter("@mamonhoc", mamonhoc));
                }

                // Thực thi truy vấn danh sách điểm
                using (SqlCommand cmd2 = new SqlCommand(sql2, con))
                {
                    cmd2.Parameters.AddRange(parameters.ToArray());

                    SqlDataAdapter da = new SqlDataAdapter(cmd2);
                    DataTable tb = new DataTable();
                    da.Fill(tb);

                    // Hiển thị dữ liệu lên DataGridView
                    dataGridView1.DataSource = tb;
                    dataGridView1.Refresh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Đóng kết nối CSDL
                CloseConnection();
            }
        }

        private void cbo_sinhvien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo_sinhvien.SelectedIndex < 1)
            {
                txt_hoten.Text = "";
            }
            else
            {
                txt_hoten.Text = cbo_sinhvien.SelectedValue.ToString();
            }
        }

        private void cbo_lop_SelectedIndexChanged(object sender, EventArgs e)
        {
            //var
            string malop = (cbo_lop.SelectedValue is DataRowView drv) ? drv["malop"].ToString() : cbo_lop.SelectedValue?.ToString();
            //connect
            OpenConnection();
            //command
            string sql = "SELECT * FROM sinhvien";
            if (!string.IsNullOrEmpty(malop))
            {
                sql += " WHERE malop = @malop";
            }
            SqlCommand cmd = new SqlCommand(sql, con);
            if (!string.IsNullOrEmpty(malop))
            {
                cmd.Parameters.AddWithValue("@malop", malop);
            }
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

        private void btn_xuatexcel_Click(object sender, EventArgs e)
        {
            if (cbo_sinhvien.SelectedIndex <= 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy mã sinh viên từ ComboBox (kiểm tra tránh lỗi null)
            string masinhvien = cbo_sinhvien.Text;
            if (string.IsNullOrEmpty(masinhvien))
            {
                MessageBox.Show("Dữ liệu sinh viên không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataTable tb = new DataTable(); // Khai báo DataTable bên ngoài try-catch

            try
            {
                // Mở kết nối CSDL
                OpenConnection();

                // Truy vấn điểm trung bình hệ 10 của sinh viên
                string sql1 = "SELECT AVG(diemtongket) AS diemTB FROM bangdiem WHERE masinhvien = @masinhvien";
                using (SqlCommand cmd1 = new SqlCommand(sql1, con))
                {
                    cmd1.Parameters.AddWithValue("@masinhvien", masinhvien);
                    object result = cmd1.ExecuteScalar(); // Lấy giá trị duy nhất từ truy vấn

                    if (result != null && result != DBNull.Value)
                    {
                        double diemHe10 = Convert.ToDouble(result);
                        double diemHe4 = ConvertDiemHe4(diemHe10);

                        // Hiển thị lên TextBox
                        txt_diemhe10.Text = diemHe10.ToString("0.00");
                        txt_diemhe4.Text = diemHe4.ToString("0.00");
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy điểm cho sinh viên này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txt_diemhe10.Text = "";
                        txt_diemhe4.Text = "";
                    }
                }

                // Truy vấn danh sách điểm của sinh viên
                string sql2 = "SELECT " +
                             "    l.tenlop, " +
                             "    hk.tenhocky, " +
                             "    sv.hoten, " +
                             "    mh.tenmonhoc, " +
                             "    tc.sotinchi, " +
                             "    bd.diemchuyencan, " +
                             "    bd.diemgiuaky, " +
                             "    bd.diemketthuc, " +
                             "    bd.diemtongket, " +
                             "    bd.diemchu, " +
                             "    bd.masinhvien, " +
                             "    bd.lanthi " +
                             "FROM bangdiem bd " +
                             "JOIN sinhvien sv ON bd.masinhvien = sv.masinhvien " +
                             "JOIN lop l ON sv.malop = l.malop " +
                             "JOIN hocky hk ON bd.mahocky = hk.mahocky " +
                             "JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc " +
                             "JOIN tinchi tc ON mh.matinchi = tc.matinchi " +
                             "WHERE sv.masinhvien = @masinhvien";

                // Lấy giá trị từ ComboBox nếu có
                string malop = cbo_lop.SelectedValue?.ToString();
                string mahocky = cbo_hocky.SelectedValue?.ToString();
                string mamonhoc = cbo_monhoc.SelectedValue?.ToString();

                List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@masinhvien", masinhvien)
        };

                if (!string.IsNullOrEmpty(malop))
                {
                    sql2 += " AND l.malop = @malop";
                    parameters.Add(new SqlParameter("@malop", malop));
                }
                if (!string.IsNullOrEmpty(mahocky))
                {
                    sql2 += " AND hk.mahocky = @mahocky";
                    parameters.Add(new SqlParameter("@mahocky", mahocky));
                }
                if (!string.IsNullOrEmpty(mamonhoc))
                {
                    sql2 += " AND mh.mamonhoc = @mamonhoc";
                    parameters.Add(new SqlParameter("@mamonhoc", mamonhoc));
                }

                // Thực thi truy vấn danh sách điểm
                using (SqlCommand cmd2 = new SqlCommand(sql2, con))
                {
                    cmd2.Parameters.AddRange(parameters.ToArray());

                    SqlDataAdapter da = new SqlDataAdapter(cmd2);
                    da.Fill(tb); // Điền dữ liệu vào DataTable

                    // Hiển thị dữ liệu lên DataGridView
                    dataGridView1.DataSource = tb;
                    dataGridView1.Refresh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Đóng kết nối CSDL
                CloseConnection();
            }

            // Xuất Excel
            ExportExcel(tb, "BDCT");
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
            Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "K1");
            head.MergeCells = true;
            head.Value2 = "BẢNG ĐIỂM CHI TIẾT";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = 18;
            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

            // 🟢 Tạo tiêu đề cột
            string[] headers = { "LỚP", "HỌC KỲ", "MÃ SV", "HỌ TÊN", "MÔN HỌC", "TÍN CHỈ", "ĐIỂM CC", "ĐIỂM GK", "ĐIỂM THI", "ĐIỂM CHỮ", "LẦN THI" };
            string[] columns = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K" };

            for (int i = 0; i < headers.Length; i++)
            {
                Microsoft.Office.Interop.Excel.Range cl = oSheet.get_Range(columns[i] + "3", columns[i] + "3");
                cl.Value2 = headers[i];
                cl.ColumnWidth = 20;
                cl.Font.Bold = true;
                cl.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            }

            // 🟢 Chuyển dữ liệu từ DataTable vào mảng đối tượng
            object[,] arr = new object[tb.Rows.Count, 11]; // Đúng với số cột tiêu đề

            for (int r = 0; r < tb.Rows.Count; r++)
            {
                DataRow dr = tb.Rows[r];
                arr[r, 0] = dr["tenlop"];
                arr[r, 1] = dr["tenhocky"];
                arr[r, 2] = dr["masinhvien"];
                arr[r, 3] = dr["hoten"];
                arr[r, 4] = dr["tenmonhoc"];
                arr[r, 5] = dr["sotinchi"];
                arr[r, 6] = dr["diemchuyencan"];
                arr[r, 7] = dr["diemgiuaky"];
                arr[r, 8] = dr["diemtongket"];
                arr[r, 9] = dr["diemchu"];
                arr[r, 10] = dr["lanthi"];
            }

            // 🟢 Thiết lập vùng điền dữ liệu
            int rowStart = 4;
            int columnStart = 1;
            int rowEnd = rowStart + tb.Rows.Count - 1;
            int columnEnd = 11;

            // Ô bắt đầu và kết thúc điền dữ liệu
            Microsoft.Office.Interop.Excel.Range c1 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowStart, columnStart];
            Microsoft.Office.Interop.Excel.Range c2 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowEnd, columnEnd];
            Microsoft.Office.Interop.Excel.Range range = oSheet.get_Range(c1, c2);

            //Điền dữ liệu vào vùng đã thiết lập
            range.Value2 = arr;

            // 🟢 Kẻ viền bảng
            range.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

            // Căn giữa tiêu đề
            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "K3");
            rowHead.Interior.ColorIndex = 15;
            rowHead.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
        }
    }
}
