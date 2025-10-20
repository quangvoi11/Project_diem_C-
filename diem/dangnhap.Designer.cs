namespace diem
{
    partial class dangnhap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_huy = new System.Windows.Forms.Button();
            this.txt_nhaptaikhoan = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_nhapmatkhau = new System.Windows.Forms.TextBox();
            this.btn_dangnhap = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_huy
            // 
            this.btn_huy.AutoSize = true;
            this.btn_huy.Font = new System.Drawing.Font("Times New Roman", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_huy.Location = new System.Drawing.Point(552, 284);
            this.btn_huy.Name = "btn_huy";
            this.btn_huy.Size = new System.Drawing.Size(75, 36);
            this.btn_huy.TabIndex = 4;
            this.btn_huy.Text = "Hủy";
            this.btn_huy.UseVisualStyleBackColor = true;
            this.btn_huy.Click += new System.EventHandler(this.btn_huy_Click);
            // 
            // txt_nhaptaikhoan
            // 
            this.txt_nhaptaikhoan.Font = new System.Drawing.Font("Times New Roman", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nhaptaikhoan.ForeColor = System.Drawing.Color.Gray;
            this.txt_nhaptaikhoan.Location = new System.Drawing.Point(420, 152);
            this.txt_nhaptaikhoan.Name = "txt_nhaptaikhoan";
            this.txt_nhaptaikhoan.Size = new System.Drawing.Size(350, 33);
            this.txt_nhaptaikhoan.TabIndex = 1;
            this.txt_nhaptaikhoan.Text = "Nhập tài khoản";
            this.txt_nhaptaikhoan.Enter += new System.EventHandler(this.txt_nhaptaikhoan_Enter);
            this.txt_nhaptaikhoan.Leave += new System.EventHandler(this.txt_nhaptaikhoan_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(413, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(302, 37);
            this.label1.TabIndex = 5;
            this.label1.Text = "Chào Mừng Trở Lại";
            // 
            // txt_nhapmatkhau
            // 
            this.txt_nhapmatkhau.Font = new System.Drawing.Font("Times New Roman", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nhapmatkhau.ForeColor = System.Drawing.Color.Gray;
            this.txt_nhapmatkhau.Location = new System.Drawing.Point(420, 206);
            this.txt_nhapmatkhau.Name = "txt_nhapmatkhau";
            this.txt_nhapmatkhau.PasswordChar = '*';
            this.txt_nhapmatkhau.Size = new System.Drawing.Size(350, 33);
            this.txt_nhapmatkhau.TabIndex = 2;
            this.txt_nhapmatkhau.Text = "Nhập mật khẩu";
            this.txt_nhapmatkhau.Enter += new System.EventHandler(this.txt_nhapmatkhau_Enter);
            this.txt_nhapmatkhau.Leave += new System.EventHandler(this.txt_nhapmatkhau_Leave);
            // 
            // btn_dangnhap
            // 
            this.btn_dangnhap.AutoSize = true;
            this.btn_dangnhap.Font = new System.Drawing.Font("Times New Roman", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_dangnhap.Location = new System.Drawing.Point(642, 284);
            this.btn_dangnhap.Name = "btn_dangnhap";
            this.btn_dangnhap.Size = new System.Drawing.Size(128, 36);
            this.btn_dangnhap.TabIndex = 3;
            this.btn_dangnhap.Text = "Đăng Nhập";
            this.btn_dangnhap.UseVisualStyleBackColor = true;
            this.btn_dangnhap.Click += new System.EventHandler(this.btn_dangnhap_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Image = global::diem.Properties.Resources.quan_tri_doanh_nghiep;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(400, 403);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // dangnhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 403);
            this.Controls.Add(this.btn_dangnhap);
            this.Controls.Add(this.txt_nhapmatkhau);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_nhaptaikhoan);
            this.Controls.Add(this.btn_huy);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "dangnhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ĐĂNG NHẬP";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_huy;
        private System.Windows.Forms.TextBox txt_nhaptaikhoan;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_nhapmatkhau;
        private System.Windows.Forms.Button btn_dangnhap;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}