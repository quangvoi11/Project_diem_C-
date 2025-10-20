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

using System.Windows.Forms.DataVisualization.Charting;
using diem.thong;


namespace diem.quang
{
    public partial class thongkemonhoc: UserControl
    {
        //         taskkill /IM diem.exe /F:  cái này quan trọng phết (để im đây cho T)!!
        SqlConnection con = quanlydiem.con;

        private void OpenConnection()
        {
            if (con.State == ConnectionState.Closed) con.Open();
        }

        private void CloseConnection()
        {
            if (con.State == ConnectionState.Open) con.Close();
        }
        public thongkemonhoc()
        {
            InitializeComponent();
            loadthongke1();
            loadthongke2();
            loadthongke3();
            loadthongke4();
            Load_combo_hocky();
            //LocThongKeTheoHocKy();

        }


        public void Load_combo_hocky()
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
            r["tenhocky"] = "---học kỳ---";
            tb.Rows.InsertAt(r, 0);
            //comboBox
            cb_hocky.DataSource = tb;
            cb_hocky.ValueMember = "mahocky";
            cb_hocky.DisplayMember = "tenhocky";
        }





        private void loadthongke1()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Titles.Clear();
            chart1.Legends.Clear();

            // ChartArea + series (giữ như bạn muốn)
            ChartArea chartArea1 = new ChartArea("MainArea");
            chartArea1.BackColor = Color.WhiteSmoke;
            chartArea1.AxisX.Title = "Tên môn học";
            chartArea1.AxisX.TitleFont = new Font("Segoe UI", 11, FontStyle.Bold);
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisX.LabelStyle.Font = new Font("Segoe UI", 9);
            chartArea1.AxisX.Interval = 1;
            chartArea1.AxisX.LabelStyle.Angle = -35;
            chartArea1.AxisY.Title = "Số lượng sinh viên";
            chartArea1.AxisY.TitleFont = new Font("Segoe UI", 11, FontStyle.Bold);
            chartArea1.AxisY.LabelStyle.Font = new Font("Segoe UI", 9);
            chartArea1.AxisY.MajorGrid.LineColor = Color.LightGray;
            chart1.ChartAreas.Add(chartArea1);

            Series series1 = new Series("Số lượng sinh viên");
            series1.ChartType = SeriesChartType.Column;
            series1.Color = Color.FromArgb(72, 133, 237);
            series1.BackGradientStyle = GradientStyle.VerticalCenter;
            series1.BorderColor = Color.FromArgb(50, 50, 50);
            series1.BorderWidth = 1;
            series1.IsValueShownAsLabel = true;
            series1.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            series1.LabelForeColor = Color.Black;

            // --- xây dựng query động đúng thứ tự: WHERE trước GROUP BY ---
            string query = @"
        SELECT mh.tenmonhoc, COUNT(DISTINCT bd.masinhvien) AS soluong_sv
        FROM bangdiem bd
        JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc
        WHERE 1=1
    ";

            // Nếu có chọn học kỳ (cb_hocky) thì thêm điều kiện
            object hockyValue = null;
            if (cb_hocky.SelectedItem != null)
            {
                DataRowView drv = cb_hocky.SelectedItem as DataRowView;
                if (drv != null && drv["mahocky"] != DBNull.Value)
                {
                    hockyValue = drv["mahocky"];
                    query += " AND bd.mahocky = @mahocky";
                }
            }

            // thêm nhóm và sắp xếp
            query += @"
        GROUP BY mh.tenmonhoc
        ORDER BY soluong_sv DESC
    ";

            // --- thực thi command với parameter (nếu có) ---
            OpenConnection();
            using (SqlCommand cmd1 = new SqlCommand(query, con))
            {
                if (hockyValue != null)
                    cmd1.Parameters.AddWithValue("@mahocky", Convert.ToInt32(hockyValue));

                using (SqlDataReader reader1 = cmd1.ExecuteReader())
                {
                    while (reader1.Read())
                    {
                        series1.Points.AddXY(reader1["tenmonhoc"].ToString(),
                                             Convert.ToInt32(reader1["soluong_sv"]));
                    }
                }
            }
            CloseConnection();

            chart1.Series.Add(series1);

            Title title1 = new Title("SỐ LƯỢNG SINH VIÊN ĐĂNG KÝ THEO MÔN HỌC",
                                     Docking.Top,
                                     new Font("Segoe UI", 14, FontStyle.Bold),
                                     Color.FromArgb(33, 37, 41));
            chart1.Titles.Add(title1);

            Legend legend1 = new Legend("Legend1");
            legend1.Font = new Font("Segoe UI", 9);
            legend1.BackColor = Color.Transparent;
            chart1.Legends.Add(legend1);
        }










        private void loadthongke2()
        {
            chart2.Series.Clear();
            chart2.ChartAreas.Clear();
            chart2.Titles.Clear();
            chart2.Legends.Clear();

            // Tạo vùng biểu đồ
            ChartArea chartArea2 = new ChartArea("PieArea");
            chartArea2.BackColor = Color.WhiteSmoke;
            chartArea2.Area3DStyle.Enable3D = true;
            chartArea2.Area3DStyle.Inclination = 20;
            chartArea2.Area3DStyle.Rotation = 15;
            chartArea2.Area3DStyle.LightStyle = LightStyle.Realistic;
            chart2.ChartAreas.Add(chartArea2);

            // Series dữ liệu
            Series series2 = new Series("Tỷ lệ qua/trượt");
            series2.ChartType = SeriesChartType.Pie;
            series2.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            series2.LabelForeColor = Color.Black;
            series2.IsValueShownAsLabel = true;
            series2["PieLabelStyle"] = "Outside";
            series2["PieLineColor"] = "Gray";
            series2["PieDrawingStyle"] = "SoftEdge";

            // ===== XÂY DỰNG QUERY VỚI ĐIỀU KIỆN HỌC KỲ =====
            string query2 = @"
                    SELECT 
                        SUM(CASE WHEN diemchu = 'F' AND lanthi = 2 THEN 1 ELSE 0 END) AS SoTruot,
                        SUM(CASE WHEN NOT (diemchu = 'F' AND lanthi = 2) THEN 1 ELSE 0 END) AS SoQua
                    FROM bangdiem
                    WHERE 1=1";

            // Kiểm tra nếu có chọn học kỳ
            object hockyValue = null;
            if (cb_hocky.SelectedItem != null)
            {
                DataRowView drv = cb_hocky.SelectedItem as DataRowView;
                if (drv != null && drv["mahocky"] != DBNull.Value)
                {
                    hockyValue = drv["mahocky"];
                    query2 += " AND mahocky = @mahocky";
                }
            }

            // Dữ liệu
            OpenConnection();
            using (SqlCommand cmd2 = new SqlCommand(query2, con))
            {
                if (hockyValue != null)
                    cmd2.Parameters.AddWithValue("@mahocky", Convert.ToInt32(hockyValue));

                using (SqlDataReader reader2 = cmd2.ExecuteReader())
                {
                    if (reader2.Read())
                    {
                        // ===== FIX: Kiểm tra DBNull trước khi convert =====
                        int soTruot = reader2["SoTruot"] != DBNull.Value
                            ? Convert.ToInt32(reader2["SoTruot"])
                            : 0;
                        int soQua = reader2["SoQua"] != DBNull.Value
                            ? Convert.ToInt32(reader2["SoQua"])
                            : 0;

                        // Nếu không có dữ liệu gì cả
                        if (soTruot == 0 && soQua == 0)
                        {
                            series2.Points.AddXY("Không có dữ liệu", 1);
                            series2.Points[0].Color = Color.LightGray;
                        }
                        else
                        {
                            series2.Points.AddXY("Qua môn", soQua);
                            series2.Points.AddXY("Trượt môn", soTruot);

                            series2.Points[0].Color = Color.FromArgb(88, 214, 141); // xanh lá
                            series2.Points[1].Color = Color.FromArgb(231, 76, 60);  // đỏ
                        }
                    }
                }
            }
            CloseConnection();

            chart2.Series.Add(series2);

            // Tiêu đề
            Title title2 = new Title("TỶ LỆ SINH VIÊN QUA / TRƯỢT MÔN",
                                     Docking.Top, new Font("Segoe UI", 14, FontStyle.Bold),
                                     Color.FromArgb(33, 37, 41));
            chart2.Titles.Add(title2);

            // Chú thích
            Legend legend2 = new Legend("Legend2");
            legend2.Font = new Font("Segoe UI", 9);
            legend2.BackColor = Color.Transparent;
            legend2.Docking = Docking.Bottom;
            chart2.Legends.Add(legend2);
        }



        


        private void loadthongke3()
        {
            chart3.Series.Clear();
            chart3.ChartAreas.Clear();
            chart3.Titles.Clear();
            chart3.Legends.Clear();

            // ===== Tạo vùng biểu đồ =====
            ChartArea area = new ChartArea("AverageArea");
            area.BackColor = Color.WhiteSmoke;
            area.AxisX.Title = "Tên môn học";
            area.AxisX.TitleFont = new Font("Segoe UI", 11, FontStyle.Bold);
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9);
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -35;

            area.AxisY.Title = "Điểm trung bình";
            area.AxisY.TitleFont = new Font("Segoe UI", 11, FontStyle.Bold);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9);
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.Maximum = 10; // điểm tối đa

            chart3.ChartAreas.Add(area);

            // ===== Series =====
            Series series = new Series("Điểm trung bình");
            series.ChartType = SeriesChartType.Column;
            series.Color = Color.FromArgb(255, 193, 7); // vàng pastel
            series.BackGradientStyle = GradientStyle.VerticalCenter;
            series.BorderColor = Color.Gray;
            series.BorderWidth = 1;
            series.IsValueShownAsLabel = true;
            series.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            series.LabelForeColor = Color.Black;

            // ===== XÂY DỰNG QUERY VỚI ĐIỀU KIỆN HỌC KỲ =====
            string query = @"
                        SELECT mh.tenmonhoc, ROUND(AVG(bd.diemketthuc), 2) AS DiemTB
                        FROM bangdiem bd
                        JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc
                        WHERE 1=1";

            // Kiểm tra nếu có chọn học kỳ
            object hockyValue = null;
            if (cb_hocky.SelectedItem != null)
            {
                DataRowView drv = cb_hocky.SelectedItem as DataRowView;
                if (drv != null && drv["mahocky"] != DBNull.Value)
                {
                    hockyValue = drv["mahocky"];
                    query += " AND bd.mahocky = @mahocky";
                }
            }

            query += @"
                    GROUP BY mh.tenmonhoc
                    ORDER BY mh.tenmonhoc";

            // ===== Lấy dữ liệu =====
            OpenConnection();
            bool hasData = false;
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (hockyValue != null)
                    cmd.Parameters.AddWithValue("@mahocky", Convert.ToInt32(hockyValue));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        hasData = true;
                        string tenMon = reader["tenmonhoc"].ToString();
                        // ===== FIX: Kiểm tra DBNull trước khi convert =====
                        double diemTB = reader["DiemTB"] != DBNull.Value
                            ? Convert.ToDouble(reader["DiemTB"])
                            : 0;
                        series.Points.AddXY(tenMon, diemTB);
                    }
                }
            }
            CloseConnection();

            // Nếu không có dữ liệu, hiển thị thông báo
            if (!hasData)
            {
                series.Points.AddXY("Không có dữ liệu", 0);
                series.Points[0].Color = Color.LightGray;
            }

            chart3.Series.Add(series);

            // ===== Tiêu đề =====
            Title title = new Title("ĐIỂM TRUNG BÌNH CHUNG THEO MÔN HỌC",
                                    Docking.Top, new Font("Segoe UI", 14, FontStyle.Bold),
                                    Color.FromArgb(33, 37, 41));
            chart3.Titles.Add(title);

            // ===== Legend =====
            Legend legend = new Legend("Legend");
            legend.Font = new Font("Segoe UI", 9);
            legend.BackColor = Color.Transparent;
            chart3.Legends.Add(legend);
        }

        private void loadthongke4()
        {
            chart4.Series.Clear();
            chart4.ChartAreas.Clear();
            chart4.Titles.Clear();
            chart4.Legends.Clear();

            // ===== Chart Area =====
            ChartArea area = new ChartArea("CompareArea");
            area.BackColor = Color.WhiteSmoke;
            area.AxisX.Title = "Tên lớp học";
            area.AxisX.TitleFont = new Font("Segoe UI", 11, FontStyle.Bold);
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9);
            area.AxisX.LabelStyle.Angle = -35;

            area.AxisY.Title = "Điểm trung bình";
            area.AxisY.TitleFont = new Font("Segoe UI", 11, FontStyle.Bold);
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9);
            area.AxisY.Maximum = 10;

            chart4.ChartAreas.Add(area);

            // ===== XÂY DỰNG QUERY VỚI ĐIỀU KIỆN HỌC KỲ =====
                string query = @"
                    SELECT l.tenlop, mh.tenmonhoc, ROUND(AVG(bd.diemketthuc), 2) AS DiemTB
                    FROM bangdiem bd
                    JOIN sinhvien sv ON bd.masinhvien = sv.masinhvien
                    JOIN lop l ON sv.malop = l.malop
                    JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc
                    WHERE 1=1";

            // Kiểm tra nếu có chọn học kỳ
            object hockyValue = null;
            if (cb_hocky.SelectedItem != null)
            {
                DataRowView drv = cb_hocky.SelectedItem as DataRowView;
                if (drv != null && drv["mahocky"] != DBNull.Value)
                {
                    hockyValue = drv["mahocky"];
                    query += " AND bd.mahocky = @mahocky";
                }
            }

            query += @"
                GROUP BY l.tenlop, mh.tenmonhoc
                ORDER BY mh.tenmonhoc, l.tenlop";

            // ===== Lấy dữ liệu =====
            OpenConnection();
            Dictionary<string, Dictionary<string, double>> data = new Dictionary<string, Dictionary<string, double>>();
            HashSet<string> danhSachLop = new HashSet<string>();

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (hockyValue != null)
                    cmd.Parameters.AddWithValue("@mahocky", Convert.ToInt32(hockyValue));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string tenLop = reader["tenlop"].ToString();
                        string tenMon = reader["tenmonhoc"].ToString();
                        // ===== FIX: Kiểm tra DBNull trước khi convert =====
                        double diemTB = reader["DiemTB"] != DBNull.Value
                            ? Convert.ToDouble(reader["DiemTB"])
                            : 0;

                        if (!data.ContainsKey(tenMon))
                            data[tenMon] = new Dictionary<string, double>();

                        data[tenMon][tenLop] = diemTB;
                        danhSachLop.Add(tenLop);
                    }
                }
            }
            CloseConnection();

            // ===== Kiểm tra nếu không có dữ liệu =====
            if (data.Count == 0)
            {
                Series emptyS = new Series("Không có dữ liệu");
                emptyS.ChartType = SeriesChartType.Column;
                emptyS.IsValueShownAsLabel = true;
                emptyS.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                emptyS.Color = Color.LightGray;
                emptyS.Points.AddXY("Không có dữ liệu", 0);
                chart4.Series.Add(emptyS);
            }
            else
            {
                // ===== Thêm series cho từng môn =====
                Random rnd = new Random();
                foreach (var mon in data.Keys)
                {
                    Series s = new Series(mon);
                    s.ChartType = SeriesChartType.Column;
                    s.IsValueShownAsLabel = true;
                    s.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    s.LabelForeColor = Color.Black;
                    s.Color = Color.FromArgb(rnd.Next(80, 200), rnd.Next(80, 200), rnd.Next(80, 200));
                    s.BorderColor = Color.Gray;
                    s.BorderWidth = 1;

                    foreach (var lop in danhSachLop)
                    {
                        double diem = data[mon].ContainsKey(lop) ? data[mon][lop] : 0;
                        s.Points.AddXY(lop, diem);
                    }

                    chart4.Series.Add(s);
                }
            }

            // ===== Legend =====
            Legend legend = new Legend("Legend");
            legend.Font = new Font("Segoe UI", 9);
            legend.BackColor = Color.Transparent;
            chart4.Legends.Add(legend);

            // ===== Title =====
            Title title = new Title("SO SÁNH KẾT QUẢ GIỮA CÁC LỚP HỌC THEO MÔN",
                                    Docking.Top, new Font("Segoe UI", 14, FontStyle.Bold),
                                    Color.FromArgb(33, 37, 41));
            chart4.Titles.Add(title);
        }

        


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

       

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

       

        private void cb_hocky_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            loadthongke1();
            loadthongke2();
            loadthongke3();
            loadthongke4();
        }
    }
}
