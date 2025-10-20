using diem.giang;
using diem.hai;
using diem.quang;
using diem.thong;
using diem.vu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace diem
{
    public partial class trangchu: Form
    {
        public trangchu()
        {
            InitializeComponent();

            toolStripLabel1.Text = "Tên tài khoản: " + phiennguoidung.Instance.taikhoan;
            lbl_trangchu.Text = "Xin chào " + phiennguoidung.Instance.taikhoan + "\nBạn đang là: " + phiennguoidung.Instance.quyen;

            lbl_trangchu.Font = new Font("Times New Roman", 11, FontStyle.Bold);

        }
        public bool batloi_mail(string mail)
        {
            //trim
            mail = mail.Trim();
            //regex
            string pattern = @"^[a-zA-Z0-9][\w.-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(mail, pattern))
            {
                MessageBox.Show("Mail không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
            return false;
        }
        public bool batloi_sdt(string dienthoai)
        {
            //trim
            dienthoai = dienthoai.Trim();
            //regex
            string pattern = @"^(84|0[3-9])[0-9]{8}$";
            if (!Regex.IsMatch(dienthoai, pattern))
            {
                MessageBox.Show("Điện thoại không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
            return false;

        }

        private void menu_trangchu_Click(object sender, EventArgs e)
        {
            panel_main.Controls.Clear(); // Xóa nội dung cũ

            trangchu frmTrangChu = new trangchu(); // Tạo form trang chủ mới
            Control panelTrangChu = frmTrangChu.Controls["panel_main"]; // Lấy panel_main từ trangchu
            
            panelTrangChu.Dock = DockStyle.Fill; // Đổ đầy vào panel_main
            panel_main.Controls.Add(panelTrangChu); // Thêm vào panel_main hiện tại

            this.Text = "TRANG CHỦ"; // Đổi tiêu đề Form
        }

        private void btn_khoahoc_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            khoahoc khoahoc = new khoahoc();
            khoahoc.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(khoahoc); // Thêm vào panel

            this.Text = "KHÓA HỌC"; // Đặt tiêu đề form
        }

        private void vềTrangChủToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel_main.Controls.Clear(); // Xóa nội dung cũ

            trangchu frmTrangChu = new trangchu(); // Tạo form trang chủ mới
            Control panelTrangChu = frmTrangChu.Controls["panel_main"]; // Lấy panel_main từ trangchu

            panelTrangChu.Dock = DockStyle.Fill; // Đổ đầy vào panel_main
            panel_main.Controls.Add(panelTrangChu); // Thêm vào panel_main hiện tại

            this.Text = "TRANG CHỦ"; // Đổi tiêu đề Form
        }

        private void quảnLýTàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            taikhoan taikhoan = new taikhoan();
            taikhoan.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(taikhoan); // Thêm vào panel

            this.Text = "TÀI KHOẢN"; // Đặt tiêu đề form
        }

        private void btn_diemquatrinh_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen == "STUDENT")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            diemquatrinh diemquatrinh = new diemquatrinh();
            diemquatrinh.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(diemquatrinh); // Thêm vào panel

            this.Text = "ĐIỂM QUÁ TRÌNH"; // Đặt tiêu đề form
        }

        private void menu_dangxuat_Click(object sender, EventArgs e)
        {
            phiennguoidung.Instance.Clear();
            dangnhap dangnhap = new dangnhap();
            dangnhap.Show();
            this.Hide();
        }

        private void btn_bangdiem_Click(object sender, EventArgs e)
        {
            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            bangdiemchitiet bangdiem = new bangdiemchitiet();
            bangdiem.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(bangdiem); // Thêm vào panel

            this.Text = "BẢNG ĐIỂM CHI TIẾT"; // Đặt tiêu đề form
        }

        private void btn_diemthi_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen == "STUDENT")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            diemthi diemthi = new diemthi();
            diemthi.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(diemthi); // Thêm vào panel

            this.Text = "ĐIỂM THI"; // Đặt tiêu đề form
        }

        private void btn_diemthilai_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen == "STUDENT")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            diemthilai diemthilai = new diemthilai();
            diemthilai.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(diemthilai); // Thêm vào panel

            this.Text = "ĐIỂM THI LẠI"; // Đặt tiêu đề form
        }

        private void btn_bangdiemlop_Click(object sender, EventArgs e)
        {
            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            bangdiemtonghop bangdiemlop = new bangdiemtonghop();
            bangdiemlop.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(bangdiemlop); // Thêm vào panel

            this.Text = "BẢNG ĐIỂM TỔNG HỢP"; // Đặt tiêu đề form
        }

        private void btn_thongke_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen == "STUDENT")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            thongkemonhoc thongkemonhoc = new thongkemonhoc();
            thongkemonhoc.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(thongkemonhoc); // Thêm vào panel

            this.Text = "THỐNG KÊ"; // Đặt tiêu đề form
        }

        private void btn_khenthuong_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen == "STUDENT")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            hocbong hocbong = new hocbong();
            hocbong.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(hocbong); // Thêm vào panel

            this.Text = "KHEN THƯỞNG"; // Đặt tiêu đề form
        }

        private void btn_khoa_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            khoa khoa = new khoa();
            khoa.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(khoa); // Thêm vào panel

            this.Text = "KHOA"; // Đặt tiêu đề form
        }

        private void btn_giangvien_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            giangvien giangvien = new giangvien();
            giangvien.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(giangvien); // Thêm vào panel

            this.Text = "GIẢNG VIÊN"; // Đặt tiêu đề form
        }

        private void btn_nganh_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            nganh nganh = new nganh();
            nganh.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(nganh); // Thêm vào panel

            this.Text = "NGÀNH"; // Đặt tiêu đề form
        }

        private void btn_khoahoc_Click_1(object sender, EventArgs e)
        {
            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            khoahoc khoahoc = new khoahoc();
            khoahoc.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(khoahoc); // Thêm vào panel

            this.Text = "KHÓA HỌC"; // Đặt tiêu đề form
        }

        private void btn_hedaotao_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            hedaotao hedaotao = new hedaotao();
            hedaotao.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(hedaotao); // Thêm vào panel

            this.Text = "HỆ ĐÀO TẠO"; // Đặt tiêu đề form
        }

        private void btn_lop_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            lop lop = new lop();
            lop.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(lop); // Thêm vào panel

            this.Text = "LỚP"; // Đặt tiêu đề form
        }

        private void btn_sinhvien_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            sinhvien sinhvien = new sinhvien();
            sinhvien.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(sinhvien); // Thêm vào panel

            this.Text = "SINH VIÊN"; // Đặt tiêu đề form
        }

        private void btn_tinchi_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            tinchi tinchi = new tinchi();
            tinchi.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(tinchi); // Thêm vào panel

            this.Text = "TÍN CHỈ"; // Đặt tiêu đề form
        }

        private void btn_theloai_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            theloai theloai = new theloai();
            theloai.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(theloai); // Thêm vào panel

            this.Text = "THỂ LOẠI"; // Đặt tiêu đề form
        }

        private void btn_monhoc_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            monhoc monhoc = new monhoc();
            monhoc.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(monhoc); // Thêm vào panel

            this.Text = "MÔN HỌC"; // Đặt tiêu đề form
        }

        private void btn_hocky_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            hocky hocky = new hocky();
            hocky.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(hocky); // Thêm vào panel

            this.Text = "HỌC KỲ"; // Đặt tiêu đề form
        }

        private void btn_phonghoc_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            phonghoc phonghoc = new phonghoc();
            phonghoc.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(phonghoc); // Thêm vào panel

            this.Text = "PHÒNG HỌC"; // Đặt tiêu đề form
        }

        private void btn_phancong_Click(object sender, EventArgs e)
        {
            if (phiennguoidung.Instance.quyen != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            phancong phancong = new phancong();
            phancong.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(phancong); // Thêm vào panel

            this.Text = "PHÂN CÔNG"; // Đặt tiêu đề form
        }

        private void menu_doimatkhau_Click(object sender, EventArgs e)
        {
            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            doimatkhau doimatkhau = new doimatkhau();
            doimatkhau.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(doimatkhau); // Thêm vào panel

            this.Text = "ĐỔI MẬT KHẨU"; // Đặt tiêu đề form
        }

        private void menu_hoso_Click(object sender, EventArgs e)
        {
            panel_main.Controls.Clear(); // Xóa control cũ (nếu có)

            hoso hoso = new hoso();
            hoso.Dock = DockStyle.Fill; // Đổ đầy panel

            panel_main.Controls.Add(hoso); // Thêm vào panel

            this.Text = "HỒ SƠ"; // Đặt tiêu đề form
        }
    }
}
