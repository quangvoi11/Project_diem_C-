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


namespace diem.giang
{
    public partial class thongke: UserControl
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

        public thongke()
        {
            InitializeComponent();
            //LoadBieuDo();
            //LoadBieuDo2();
            LoadThongKe();
        }

        private void LoadThongKe()
        {
            // Biểu đồ thống kê theo sinh viên
            chart1.Series.Clear();
            Series series1 = new Series("Điểm Trung Bình Sinh Viên");
            series1.ChartType = SeriesChartType.Column;
            OpenConnection();
            string query1 = "SELECT sv.masinhvien, sv.hoten, AVG(bd.diemketthuc) AS 'diemtb' FROM sinhvien sv JOIN bangdiem bd ON sv.masinhvien = bd.masinhvien GROUP BY sv.masinhvien, sv.hoten";
            SqlCommand cmd1 = new SqlCommand(query1, con);
            SqlDataReader reader1 = cmd1.ExecuteReader();
            while (reader1.Read())
            {
                series1.Points.AddXY(reader1["masinhvien"].ToString(), Convert.ToDouble(reader1["diemtb"]));
            }
            CloseConnection();
            chart1.Series.Add(series1);
            chart1.Titles.Add("Thống kê điểm trung bình sinh viên");
            chart1.Titles[0].Font = new Font("Times New Roman", 13, FontStyle.Bold);

            // Biểu đồ thống kê theo môn học
            chart2.Series.Clear();
            Series series2 = new Series("Điểm Trung Bình Môn Học");
            series2.ChartType = SeriesChartType.Pie;
            OpenConnection();
            string query2 = "SELECT mh.tenmonhoc, AVG(bd.diemketthuc) AS 'diemtb' FROM bangdiem bd JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc GROUP BY mh.tenmonhoc";
            SqlCommand cmd2 = new SqlCommand(query2, con);
            SqlDataReader reader2 = cmd2.ExecuteReader();
            while (reader2.Read())
            {
                series2.Points.AddXY(reader2["tenmonhoc"].ToString(), Convert.ToDouble(reader2["diemtb"]));
            }
            CloseConnection();
            chart2.Series.Add(series2);
            chart2.ChartAreas[0].Area3DStyle.Enable3D = true;
            chart2.Titles.Add("Thống kê điểm môn học");
            chart2.Titles[0].Font = new Font("Times New Roman", 13, FontStyle.Bold);

            // Biểu đồ thống kê theo học kỳ / năm học
            chart3.Series.Clear();
            Series series3 = new Series("Thống kê học kỳ / năm học");
            series3.ChartType = SeriesChartType.Bar;
            OpenConnection();
            string query3 = "SELECT hk.mahocky, kh.tenkhoahoc, COUNT(DISTINCT sv.masinhvien) AS 'so_sv' FROM bangdiem bd\r\n                JOIN sinhvien sv ON bd.masinhvien = sv.masinhvien\r\n                JOIN lop l ON sv.malop = l.malop\r\n                JOIN hocky hk ON bd.mahocky = hk.mahocky\r\n                JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc\r\n                JOIN tinchi tc ON mh.matinchi = tc.matinchi\r\n                JOIN nganh n ON l.manganh = n.manganh\r\n                JOIN khoahoc kh ON l.makhoahoc = kh.makhoahoc GROUP BY hk.mahocky, kh.tenkhoahoc";
            SqlCommand cmd3 = new SqlCommand(query3, con);
            SqlDataReader reader3 = cmd3.ExecuteReader();
            while (reader3.Read())
            {
                series3.Points.AddXY(reader3["mahocky"].ToString() + " " + reader3["tenkhoahoc"].ToString(), Convert.ToInt32(reader3["so_sv"]));
            }
            CloseConnection();
            chart3.Series.Add(series3);
            chart3.Titles.Add("Thống kê số lượng sinh viên theo học kỳ");
            chart3.Titles[0].Font = new Font("Times New Roman", 13, FontStyle.Bold);

            // Biểu đồ thống kê theo lớp / khoa
            chart4.Series.Clear();
            Series series4 = new Series("Thống kê theo lớp / khoa");
            series4.ChartType = SeriesChartType.Doughnut;
            OpenConnection();
            string query4 = "SELECT l.tenlop, COUNT(sv.masinhvien) AS 'so_sv' FROM sinhvien sv JOIN lop l ON sv.malop = l.malop GROUP BY l.tenlop";
            SqlCommand cmd4 = new SqlCommand(query4, con);
            SqlDataReader reader4 = cmd4.ExecuteReader();
            while (reader4.Read())
            {
                series4.Points.AddXY(reader4["tenlop"].ToString(), Convert.ToInt32(reader4["so_sv"]));
            }
            CloseConnection();
            chart4.Series.Add(series4);
            chart4.ChartAreas[0].Area3DStyle.Enable3D = true;
            chart4.Titles.Add("Thống kê số lượng sinh viên theo lớp");
            chart4.Titles[0].Font = new Font("Times New Roman", 13, FontStyle.Bold);
        }

        private void LoadBieuDo()
        {
            chart1.Series.Clear();
            System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series("Điểm Trung Bình");
            series.ChartType = SeriesChartType.Column;
            OpenConnection();

                string query = "SELECT mh.tenmonhoc as 'tenmonhoc', AVG(bd.diemtongket) AS 'diemtongket' FROM bangdiem bd JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc GROUP BY tenmonhoc";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    series.Points.AddXY(reader["tenmonhoc"].ToString(), Convert.ToDouble(reader["diemtongket"]));
                }

            CloseConnection();
            chart1.Series.Add(series);

            // Chỉnh font cho tiêu đề
            chart1.Titles.Add("Biểu đồ kết quả môn học");
            chart1.Titles[0].Font = new System.Drawing.Font("Times New Roman", 13, FontStyle.Bold);

        }
        private void LoadBieuDo2()
        {
            chart2.Series.Clear();
            System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series("Điểm Trung Bình");
            series.ChartType = SeriesChartType.Pie;
            OpenConnection();

            string query =
                "SELECT " +
                "COUNT(CASE WHEN diemtongket >= 5 THEN 1 END) AS SoLuongDat, " +
                "COUNT(CASE WHEN diemtongket < 5 AND LanThi = 1 THEN 1 END) AS SoLuongThiLai, " +
                "COUNT(CASE WHEN diemtongket < 5 AND LanThi > 1 THEN 1 END) AS SoLuongRot " +
                "FROM BangDiem";

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                series.Points.AddXY("Đạt", Convert.ToDouble(reader["SoLuongDat"]));
                series.Points.AddXY("Thi Lại", Convert.ToDouble(reader["SoLuongThiLai"]));
                series.Points.AddXY("Rớt", Convert.ToDouble(reader["SoLuongRot"]));
            }

            reader.Close(); // Đóng reader sau khi đọc xong
            CloseConnection();

            chart2.Series.Add(series);
            chart2.ChartAreas[0].Area3DStyle.Enable3D = true; // Bật hiệu ứng 3D

            // Chỉnh font cho tiêu đề
            chart2.Titles.Add("Biểu đồ kết quả học tập");
            chart2.Titles[0].Font = new System.Drawing.Font("Times New Roman", 13, FontStyle.Bold);
        }

        private void chart4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void chart2_Click(object sender, EventArgs e)
        {

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void chart3_Click(object sender, EventArgs e)
        {

        }

        private void cb_hocky_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
