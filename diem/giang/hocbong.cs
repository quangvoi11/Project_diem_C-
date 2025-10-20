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
using diem.hai;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;

namespace diem.giang
{
    public partial class hocbong: UserControl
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

        public hocbong()
        {
            InitializeComponent();
            load_comboBox_nganh();
            load_comboBox_khoahoc();
            load_comboBox_hocky();
            load_table();
        }

        public void load_comboBox_nganh()
        {
            //connect
            OpenConnection();
            //command 
            string sql = "select * from nganh";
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
            r["manganh"] = DBNull.Value;
            r["tennganh"] = "---Ngành---";
            tb.Rows.InsertAt(r, 0);
            //comboBox
            cbo_nganh.DataSource = tb;
            cbo_nganh.ValueMember = "manganh";
            cbo_nganh.DisplayMember = "tennganh";
        }

        public void load_comboBox_khoahoc()
        {
            //connect
            OpenConnection();
            //command 
            string sql = "select * from khoahoc";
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
            r["makhoahoc"] = DBNull.Value;
            r["tenkhoahoc"] = "---Khóa học---";
            tb.Rows.InsertAt(r, 0);
            //comboBox
            cbo_khoahoc.DataSource = tb;
            cbo_khoahoc.ValueMember = "makhoahoc";
            cbo_khoahoc.DisplayMember = "tenkhoahoc";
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
        public void load_table()
        {
            //connect
            OpenConnection();
            //command 
            String sql = @"
                SELECT 
                    n.tennganh as 'Ngành', 
                    kh.tenkhoahoc as 'Khóa học', 
                    hk.tenhocky as 'Học kỳ', 
                    l.tenlop as 'Lớp', 
                    bd.masinhvien as 'Mã SV', 
                    sv.hoten as 'Họ tên', 
                    SUM(tc.sotinchi) AS 'Tổng tín chỉ',
                    -- Tính điểm hệ 4
                    SUM(
                        CASE 
                            WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                            WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                            WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                            WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                            WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                            WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                            WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                            ELSE 0
                        END
                    ) / NULLIF(SUM(tc.sotinchi), 0) AS 'Điểm hệ 4',
        
                    -- Tính điểm hệ 10 (Chuyển từ hệ 4 sang hệ 10)
                    (SUM(
                        CASE 
                            WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                            WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                            WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                            WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                            WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                            WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                            WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                            ELSE 0
                        END
                    ) / NULLIF(SUM(tc.sotinchi), 0)) * 2.5 AS 'Điểm hệ 10',
        
                    -- Tính điểm trung bình để xếp loại
                    CASE
                        WHEN (SUM(
                            CASE 
                                WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                                WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                                WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                                WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                                WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                                WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                                WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                                ELSE 0
                            END
                        ) / NULLIF(SUM(tc.sotinchi), 0)) >= 3.6 THEN N'Xuất sắc'
                        WHEN (SUM(
                            CASE 
                                WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                                WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                                WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                                WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                                WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                                WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                                WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                                ELSE 0
                            END
                        ) / NULLIF(SUM(tc.sotinchi), 0)) >= 3.2 THEN N'Giỏi'
                        WHEN (SUM(
                            CASE 
                                WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                                WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                                WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                                WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                                WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                                WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                                WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                                ELSE 0
                            END
                        ) / NULLIF(SUM(tc.sotinchi), 0)) >= 2.5 THEN 'Khá'
                        WHEN (SUM(
                            CASE 
                                WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                                WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                                WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                                WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                                WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                                WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                                WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                                ELSE 0
                            END
                        ) / NULLIF(SUM(tc.sotinchi), 0)) >= 2.0 THEN 'Trung bình'
                        ELSE 'Yếu'
                    END AS 'Xếp loại'
                FROM bangdiem bd
                JOIN sinhvien sv ON bd.masinhvien = sv.masinhvien
                JOIN lop l ON sv.malop = l.malop
                JOIN hocky hk ON bd.mahocky = hk.mahocky
                JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc
                JOIN tinchi tc ON mh.matinchi = tc.matinchi
                JOIN nganh n ON l.manganh = n.manganh
                JOIN khoahoc kh ON l.makhoahoc = kh.makhoahoc
                GROUP BY 
                    n.tennganh, 
                    kh.tenkhoahoc, 
                    hk.tenhocky, 
                    l.tenlop, 
                    bd.masinhvien, 
                    sv.hoten 
            ";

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

        private void LoadData()
        {
            String sql = @"
                SELECT 
                    n.tennganh as 'Ngành', 
                    kh.tenkhoahoc as 'Khóa học', 
                    hk.tenhocky as 'Học kỳ', 
                    l.tenlop as 'Lớp', 
                    bd.masinhvien as 'Mã SV', 
                    sv.hoten as 'Họ tên', 
                    SUM(tc.sotinchi) AS 'Tổng tín chỉ',
                    -- Tính điểm hệ 4
                    SUM(
                        CASE 
                            WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                            WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                            WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                            WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                            WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                            WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                            WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                            ELSE 0
                        END
                    ) / NULLIF(SUM(tc.sotinchi), 0) AS 'Điểm hệ 4',
        
                    -- Tính điểm hệ 10 (Chuyển từ hệ 4 sang hệ 10)
                    (SUM(
                        CASE 
                            WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                            WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                            WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                            WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                            WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                            WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                            WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                            ELSE 0
                        END
                    ) / NULLIF(SUM(tc.sotinchi), 0)) * 2.5 AS 'Điểm hệ 10',
        
                    -- Tính điểm trung bình để xếp loại
                    CASE
                        WHEN (SUM(
                            CASE 
                                WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                                WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                                WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                                WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                                WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                                WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                                WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                                ELSE 0
                            END
                        ) / NULLIF(SUM(tc.sotinchi), 0)) >= 3.6 THEN N'Xuất sắc'
                        WHEN (SUM(
                            CASE 
                                WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                                WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                                WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                                WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                                WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                                WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                                WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                                ELSE 0
                            END
                        ) / NULLIF(SUM(tc.sotinchi), 0)) >= 3.2 THEN N'Giỏi'
                        WHEN (SUM(
                            CASE 
                                WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                                WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                                WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                                WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                                WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                                WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                                WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                                ELSE 0
                            END
                        ) / NULLIF(SUM(tc.sotinchi), 0)) >= 2.5 THEN 'Khá'
                        WHEN (SUM(
                            CASE 
                                WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                                WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                                WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                                WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                                WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                                WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                                WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                                ELSE 0
                            END
                        ) / NULLIF(SUM(tc.sotinchi), 0)) >= 2.0 THEN 'Trung bình'
                        ELSE 'Yếu'
                    END AS 'Xếp loại'
                FROM bangdiem bd
                JOIN sinhvien sv ON bd.masinhvien = sv.masinhvien
                JOIN lop l ON sv.malop = l.malop
                JOIN hocky hk ON bd.mahocky = hk.mahocky
                JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc
                JOIN tinchi tc ON mh.matinchi = tc.matinchi
                JOIN nganh n ON l.manganh = n.manganh
                JOIN khoahoc kh ON l.makhoahoc = kh.makhoahoc
                WHERE 1=1";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            // --- Điều kiện theo nganh
            if (cbo_nganh.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cbo_nganh.SelectedItem;
                if (drv != null && drv["manganh"] != DBNull.Value)
                {
                    int manganh = Convert.ToInt32(drv["manganh"]);
                    sql += " AND n.manganh = @manganh";
                    cmd.Parameters.AddWithValue("@manganh", manganh);
                }
            }

            // --- Điều kiện theo khoahoc
            if (cbo_khoahoc.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cbo_khoahoc.SelectedItem;
                if (drv != null && drv["makhoahoc"] != DBNull.Value)
                {
                    int makhoahoc = Convert.ToInt32(drv["makhoahoc"]);
                    sql += " AND kh.makhoahoc = @makhoahoc";
                    cmd.Parameters.AddWithValue("@makhoahoc", makhoahoc);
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

            sql += @"
                GROUP BY 
                    n.tennganh, 
                    kh.tenkhoahoc, 
                    hk.tenhocky, 
                    l.tenlop, 
                    bd.masinhvien, 
                    sv.hoten 
                    ";

            // --- Lọc theo xếp loại
            if (cbo_xeploai.Text != "---Xếp loại---")
            {
                string xepLoai = cbo_xeploai.Text;
                sql += " HAVING ";

                string diemHe4 = @"
                    (SUM(CASE 
                        WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                        WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                        WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                        WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                        WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                        WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                        WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                        ELSE 0
                    END) / NULLIF(SUM(tc.sotinchi), 0))";

                switch (xepLoai)
                {
                    case "Xuất sắc":
                        sql += $"{diemHe4} >= 3.6";
                        break;
                    case "Giỏi":
                        sql += $"{diemHe4} >= 3.2 AND {diemHe4} < 3.6";
                        break;
                    case "Khá":
                        sql += $"{diemHe4} >= 2.5 AND {diemHe4} < 3.2";
                        break;
                    case "Trung bình":
                        sql += $"{diemHe4} >= 2.0 AND {diemHe4} < 2.5";
                        break;
                    case "Yếu":
                        sql += $"{diemHe4} < 2.0";
                        break;
                }
            }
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

        private void cbo_nganh_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cbo_khoahoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();

        }

        private void cbo_hocky_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();

        }

        private void cbo_xeploai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();

        }

        private void btn_xuatexcel_Click(object sender, EventArgs e)
        {
            String sql = @"
                SELECT 
                    n.tennganh as 'Ngành', 
                    kh.tenkhoahoc as 'Khóa học', 
                    hk.tenhocky as 'Học kỳ', 
                    l.tenlop as 'Lớp', 
                    bd.masinhvien as 'Mã SV', 
                    sv.hoten as 'Họ tên', 
                    SUM(tc.sotinchi) AS 'Tổng tín chỉ',
                    -- Tính điểm hệ 4
                    SUM(
                        CASE 
                            WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                            WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                            WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                            WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                            WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                            WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                            WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                            ELSE 0
                        END
                    ) / NULLIF(SUM(tc.sotinchi), 0) AS 'Điểm hệ 4',
        
                    -- Tính điểm hệ 10 (Chuyển từ hệ 4 sang hệ 10)
                    (SUM(
                        CASE 
                            WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                            WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                            WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                            WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                            WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                            WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                            WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                            ELSE 0
                        END
                    ) / NULLIF(SUM(tc.sotinchi), 0)) * 2.5 AS 'Điểm hệ 10',
        
                    -- Tính điểm trung bình để xếp loại
                    CASE
                        WHEN (SUM(
                            CASE 
                                WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                                WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                                WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                                WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                                WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                                WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                                WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                                ELSE 0
                            END
                        ) / NULLIF(SUM(tc.sotinchi), 0)) >= 3.6 THEN N'Xuất sắc'
                        WHEN (SUM(
                            CASE 
                                WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                                WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                                WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                                WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                                WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                                WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                                WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                                ELSE 0
                            END
                        ) / NULLIF(SUM(tc.sotinchi), 0)) >= 3.2 THEN N'Giỏi'
                        WHEN (SUM(
                            CASE 
                                WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                                WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                                WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                                WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                                WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                                WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                                WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                                ELSE 0
                            END
                        ) / NULLIF(SUM(tc.sotinchi), 0)) >= 2.5 THEN 'Khá'
                        WHEN (SUM(
                            CASE 
                                WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                                WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                                WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                                WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                                WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                                WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                                WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                                ELSE 0
                            END
                        ) / NULLIF(SUM(tc.sotinchi), 0)) >= 2.0 THEN 'Trung bình'
                        ELSE 'Yếu'
                    END AS 'Xếp loại'
                FROM bangdiem bd
                JOIN sinhvien sv ON bd.masinhvien = sv.masinhvien
                JOIN lop l ON sv.malop = l.malop
                JOIN hocky hk ON bd.mahocky = hk.mahocky
                JOIN monhoc mh ON bd.mamonhoc = mh.mamonhoc
                JOIN tinchi tc ON mh.matinchi = tc.matinchi
                JOIN nganh n ON l.manganh = n.manganh
                JOIN khoahoc kh ON l.makhoahoc = kh.makhoahoc
                WHERE 1=1";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            // --- Điều kiện theo nganh
            if (cbo_nganh.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cbo_nganh.SelectedItem;
                if (drv != null && drv["manganh"] != DBNull.Value)
                {
                    int manganh = Convert.ToInt32(drv["manganh"]);
                    sql += " AND n.manganh = @manganh";
                    cmd.Parameters.AddWithValue("@manganh", manganh);
                }
            }

            // --- Điều kiện theo khoahoc
            if (cbo_khoahoc.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cbo_khoahoc.SelectedItem;
                if (drv != null && drv["makhoahoc"] != DBNull.Value)
                {
                    int makhoahoc = Convert.ToInt32(drv["makhoahoc"]);
                    sql += " AND kh.makhoahoc = @makhoahoc";
                    cmd.Parameters.AddWithValue("@makhoahoc", makhoahoc);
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

            sql += @"
                GROUP BY 
                    n.tennganh, 
                    kh.tenkhoahoc, 
                    hk.tenhocky, 
                    l.tenlop, 
                    bd.masinhvien, 
                    sv.hoten 
                    ";

            // --- Lọc theo xếp loại
            if (cbo_xeploai.Text != "---Xếp loại---")
            {
                string xepLoai = cbo_xeploai.Text;
                sql += " HAVING ";

                string diemHe4 = @"
                    (SUM(CASE 
                        WHEN bd.diemchu = 'A' THEN tc.sotinchi * 4.0
                        WHEN bd.diemchu = 'B+' THEN tc.sotinchi * 3.5
                        WHEN bd.diemchu = 'B' THEN tc.sotinchi * 3.0
                        WHEN bd.diemchu = 'C+' THEN tc.sotinchi * 2.5
                        WHEN bd.diemchu = 'C' THEN tc.sotinchi * 2.0
                        WHEN bd.diemchu = 'D' THEN tc.sotinchi * 1.0
                        WHEN bd.diemchu = 'F' THEN tc.sotinchi * 0.0
                        ELSE 0
                    END) / NULLIF(SUM(tc.sotinchi), 0))";

                switch (xepLoai)
                {
                    case "Xuất sắc":
                        sql += $"{diemHe4} >= 3.6";
                        break;
                    case "Giỏi":
                        sql += $"{diemHe4} >= 3.2 AND {diemHe4} < 3.6";
                        break;
                    case "Khá":
                        sql += $"{diemHe4} >= 2.5 AND {diemHe4} < 3.2";
                        break;
                    case "Trung bình":
                        sql += $"{diemHe4} >= 2.0 AND {diemHe4} < 2.5";
                        break;
                    case "Yếu":
                        sql += $"{diemHe4} < 2.0";
                        break;
                }
            }
            // Load data
            OpenConnection();
            cmd.CommandText = sql;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);
            CloseConnection();

            //ExportExcel(tb, "DSHB");

            ExportPDF(tb, "DSHB");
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
            Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "J1");
            head.MergeCells = true;
            head.Value2 = "HỌC BỔNG";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = 18;
            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

            // 🟢 Tạo tiêu đề cột
            string[] headers = { "NGÀNH", "KHÓA HỌC", "HỌC KỲ", "LỚP", "MÃ SV", "HỌ TÊN", "TỔNG TÍN CHỈ", "ĐIỂM HỆ 4", "ĐIỂM HỆ 10", "XẾP LOẠI" };
            string[] columns = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };

            for (int i = 0; i < headers.Length; i++)
            {
                Microsoft.Office.Interop.Excel.Range cl = oSheet.get_Range(columns[i] + "3", columns[i] + "3");
                cl.Value2 = headers[i];
                cl.ColumnWidth = 20;
                cl.Font.Bold = true;
                cl.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            }

            // 🟢 Chuyển dữ liệu từ DataTable vào mảng đối tượng
            object[,] arr = new object[tb.Rows.Count, 10]; // Đúng với số cột tiêu đề

            for (int r = 0; r < tb.Rows.Count; r++)
            {
                DataRow dr = tb.Rows[r];
                arr[r, 0] = dr["Ngành"];
                arr[r, 1] = dr["Khóa học"];
                arr[r, 2] = dr["Học kỳ"];
                arr[r, 3] = dr["Lớp"];
                arr[r, 4] = dr["Mã SV"];
                arr[r, 5] = dr["Họ tên"];
                arr[r, 6] = dr["Tổng tín chỉ"];
                arr[r, 7] = dr["Điểm hệ 4"];
                arr[r, 8] = dr["Điểm hệ 10"];
                arr[r, 9] = dr["Xếp loại"];
            }

            // 🟢 Thiết lập vùng điền dữ liệu
            int rowStart = 4;
            int columnStart = 1;
            int rowEnd = rowStart + tb.Rows.Count - 1;
            int columnEnd = 10;

            // Ô bắt đầu và kết thúc điền dữ liệu
            Microsoft.Office.Interop.Excel.Range c1 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowStart, columnStart];
            Microsoft.Office.Interop.Excel.Range c2 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowEnd, columnEnd];
            Microsoft.Office.Interop.Excel.Range range = oSheet.get_Range(c1, c2);

            //Điền dữ liệu vào vùng đã thiết lập
            range.Value2 = arr;

            // 🟢 Kẻ viền bảng
            range.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

            // Căn giữa tiêu đề
            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "J3");
            rowHead.Interior.ColorIndex = 15;
            rowHead.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
        }

        public void ExportPDF(DataTable tb, string filename)
        {
            // Đường dẫn lưu file
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "PDF Files|*.pdf";
            saveFile.FileName = filename + ".pdf";

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                Document pdfDoc = new Document(PageSize.A4.Rotate(), 10f, 10f, 20f, 20f);
                PdfWriter.GetInstance(pdfDoc, new FileStream(saveFile.FileName, FileMode.Create));
                pdfDoc.Open();

                // 🟢 Nạp font Unicode (Arial hoặc Times New Roman từ máy)
                string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                iTextSharp.text.Font titleFont = new iTextSharp.text.Font(bf, 18, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font dataFont = new iTextSharp.text.Font(bf, 11, iTextSharp.text.Font.NORMAL);

                // 🟢 Tiêu đề
                Paragraph title = new Paragraph("DANH SÁCH HỌC BỔNG", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20f;
                pdfDoc.Add(title);

                // 🟢 Tạo bảng PDF
                PdfPTable pdfTable = new PdfPTable(tb.Columns.Count);
                pdfTable.WidthPercentage = 100;

                // 🟢 Thêm tiêu đề cột
                foreach (DataColumn column in tb.Columns)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(column.ColumnName, headerFont));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    pdfTable.AddCell(cell);
                }

                // 🟢 Thêm dữ liệu
                foreach (DataRow row in tb.Rows)
                {
                    foreach (var item in row.ItemArray)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(item.ToString(), dataFont));
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        pdfTable.AddCell(cell);
                    }
                }

                //// 🟢 Đếm số cột không bao gồm "Lớp"
                //var visibleColumns = tb.Columns.Cast<DataColumn>()
                //                               .Where(c => c.ColumnName != "Lớp")
                //                               .ToList();

                //PdfPTable pdfTable = new PdfPTable(visibleColumns.Count);
                //pdfTable.WidthPercentage = 100;

                //// 🟢 Tiêu đề các cột
                //foreach (DataColumn column in visibleColumns)
                //{
                //    PdfPCell cell = new PdfPCell(new Phrase(column.ColumnName, headerFont));
                //    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                //    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                //    pdfTable.AddCell(cell);
                //}

                //// 🟢 Dữ liệu từng dòng
                //foreach (DataRow row in tb.Rows)
                //{
                //    foreach (DataColumn column in visibleColumns)
                //    {
                //        PdfPCell cell = new PdfPCell(new Phrase(row[column].ToString(), dataFont));
                //        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                //        pdfTable.AddCell(cell);
                //    }
                //}

                // 🟢 Thêm bảng vào tài liệu
                pdfDoc.Add(pdfTable);
                pdfDoc.Close();

                MessageBox.Show("Xuất PDF thành công!", "Thông báo");
            }
        }
    }
}
