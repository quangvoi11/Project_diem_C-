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
    public partial class bangdiemtonghop: UserControl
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

        public bangdiemtonghop()
        {
            InitializeComponent();
            load_comboBox_lop();
            load_comboBox_hocky();
            load_comboBox_monhoc();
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
            tb.Columns["STT"].SetOrdinal(0);
            // Gán DataTable vào DataGridView
            dataGridView1.DataSource = tb;
            dataGridView1.Refresh();
        }

        private void cbo_lop_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cbo_hocky_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();

        }

        private void cbo_monhoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();

        }
        private void LoadData()
        {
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
             "WHERE 1=1";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            // --- Điều kiện theo lớp
            if (cbo_lop.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cbo_lop.SelectedItem;
                if (drv != null && drv["malop"] != DBNull.Value)
                {
                    int malop = Convert.ToInt32(drv["malop"]);
                    sql += " AND sv.malop = @malop";
                    cmd.Parameters.AddWithValue("@malop", malop);
                }
            }

            // --- Điều kiện theo hocky
            if (cbo_hocky.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cbo_hocky.SelectedItem;
                if (drv != null && drv["mahocky"] != DBNull.Value)
                {
                    int mahocky = Convert.ToInt32(drv["mahocky"]);
                    sql += " AND hk.mahocky = @mahocky";
                    cmd.Parameters.AddWithValue("@mahocky", mahocky);
                }
            }

            // --- Điều kiện theo monhoc
            if (cbo_monhoc.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cbo_monhoc.SelectedItem;
                if (drv != null && drv["mamonhoc"] != DBNull.Value)
                {
                    int mamonhoc = Convert.ToInt32(drv["mamonhoc"]);
                    sql += " AND mh.mamonhoc = @mamonhoc";
                    cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
                }
            }
            
            // --- Điều kiện theo diemchu
            if (cbo_diemchu.SelectedItem != "---Điểm hệ 4---")
            {
                    sql += " AND bd.diemchu = @diemchu";
                    cmd.Parameters.AddWithValue("@diemchu", cbo_diemchu.Text);
            }
            
            // --- Điều kiện theo lanthi
            if (cbo_lanthi.SelectedItem != "---Lần thi---")
            {
                    sql += " AND bd.lanthi = @lanthi";
                    cmd.Parameters.AddWithValue("@lanthi", cbo_lanthi.Text);
            }
            sql += " ORDER BY sv.hoten";

            // Load data
            OpenConnection();
            cmd.CommandText = sql;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);
            CloseConnection();

            // Thêm cột STT
            if (!tb.Columns.Contains("STT"))
                tb.Columns.Add("STT", typeof(int));

            for (int i = 0; i < tb.Rows.Count; i++)
                tb.Rows[i]["STT"] = i + 1;

            tb.Columns["STT"].SetOrdinal(0);

            dataGridView1.DataSource = tb;
        }

        private void btn_xuatexcel_Click(object sender, EventArgs e)
        {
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
             "WHERE 1=1";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            // --- Điều kiện theo lớp
            if (cbo_lop.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cbo_lop.SelectedItem;
                if (drv != null && drv["malop"] != DBNull.Value)
                {
                    int malop = Convert.ToInt32(drv["malop"]);
                    sql += " AND sv.malop = @malop";
                    cmd.Parameters.AddWithValue("@malop", malop);
                }
            }

            // --- Điều kiện theo hocky
            if (cbo_hocky.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cbo_hocky.SelectedItem;
                if (drv != null && drv["mahocky"] != DBNull.Value)
                {
                    int mahocky = Convert.ToInt32(drv["mahocky"]);
                    sql += " AND hk.mahocky = @mahocky";
                    cmd.Parameters.AddWithValue("@mahocky", mahocky);
                }
            }

            // --- Điều kiện theo monhoc
            if (cbo_monhoc.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cbo_monhoc.SelectedItem;
                if (drv != null && drv["mamonhoc"] != DBNull.Value)
                {
                    int mamonhoc = Convert.ToInt32(drv["mamonhoc"]);
                    sql += " AND mh.mamonhoc = @mamonhoc";
                    cmd.Parameters.AddWithValue("@mamonhoc", mamonhoc);
                }
            }

            // --- Điều kiện theo diemchu
            if (cbo_diemchu.SelectedItem != "---Điểm hệ 4---")
            {
                sql += " AND bd.diemchu = @diemchu";
                cmd.Parameters.AddWithValue("@diemchu", cbo_diemchu.Text);
            }

            // --- Điều kiện theo lanthi
            if (cbo_lanthi.SelectedItem != "---Lần thi---")
            {
                sql += " AND bd.lanthi = @lanthi";
                cmd.Parameters.AddWithValue("@lanthi", cbo_lanthi.Text);
            }
            sql += " ORDER BY sv.hoten";

            // Load data
            OpenConnection();
            cmd.CommandText = sql;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);
            CloseConnection();

            ExportExcel(tb, "BDTH");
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
            head.Value2 = "BẢNG ĐIỂM TỔNG HỢP";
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

        private void cbo_diemchu_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cbo_lanthi_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
