namespace diem.thong
{
    partial class phonghoc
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_thoat = new System.Windows.Forms.Button();
            this.btn_trang = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_xuatexcel = new System.Windows.Forms.Button();
            this.btn_timkiem = new System.Windows.Forms.Button();
            this.btn_nhapexcel = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txt_timkiem = new System.Windows.Forms.TextBox();
            this.txt_timkiem2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_them = new System.Windows.Forms.Button();
            this.txt_soluong = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_tenphonghoc = new System.Windows.Forms.TextBox();
            this.txt_maphonghoc = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvphonghoc = new System.Windows.Forms.DataGridView();
            this.maphonghoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tenphong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.soluongchongoi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvphonghoc)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_thoat
            // 
            this.btn_thoat.Image = global::diem.Properties.Resources.icons8_exit_24;
            this.btn_thoat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_thoat.Location = new System.Drawing.Point(1030, 28);
            this.btn_thoat.Name = "btn_thoat";
            this.btn_thoat.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btn_thoat.Size = new System.Drawing.Size(130, 40);
            this.btn_thoat.TabIndex = 12;
            this.btn_thoat.Text = "Thoát";
            this.btn_thoat.UseVisualStyleBackColor = true;
            this.btn_thoat.Click += new System.EventHandler(this.btn_thoat_Click);
            // 
            // btn_trang
            // 
            this.btn_trang.Image = global::diem.Properties.Resources.icons8_white_circle_24;
            this.btn_trang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_trang.Location = new System.Drawing.Point(519, 28);
            this.btn_trang.Name = "btn_trang";
            this.btn_trang.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btn_trang.Size = new System.Drawing.Size(130, 40);
            this.btn_trang.TabIndex = 10;
            this.btn_trang.Text = "Trắng";
            this.btn_trang.UseVisualStyleBackColor = true;
            this.btn_trang.Click += new System.EventHandler(this.btn_trang_Click);
            // 
            // btn_xoa
            // 
            this.btn_xoa.Image = global::diem.Properties.Resources.icons8_delete_24;
            this.btn_xoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_xoa.Location = new System.Drawing.Point(375, 28);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btn_xoa.Size = new System.Drawing.Size(130, 40);
            this.btn_xoa.TabIndex = 9;
            this.btn_xoa.Text = "Xóa";
            this.btn_xoa.UseVisualStyleBackColor = true;
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // btn_sua
            // 
            this.btn_sua.Image = global::diem.Properties.Resources.icons8_update_24;
            this.btn_sua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_sua.Location = new System.Drawing.Point(231, 28);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btn_sua.Size = new System.Drawing.Size(130, 40);
            this.btn_sua.TabIndex = 8;
            this.btn_sua.Text = "Sửa";
            this.btn_sua.UseVisualStyleBackColor = true;
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // btn_xuatexcel
            // 
            this.btn_xuatexcel.Image = global::diem.Properties.Resources.icons8_export_excel_24;
            this.btn_xuatexcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_xuatexcel.Location = new System.Drawing.Point(885, 28);
            this.btn_xuatexcel.Name = "btn_xuatexcel";
            this.btn_xuatexcel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btn_xuatexcel.Size = new System.Drawing.Size(130, 40);
            this.btn_xuatexcel.TabIndex = 11;
            this.btn_xuatexcel.Text = "Xuất Excel";
            this.btn_xuatexcel.UseVisualStyleBackColor = true;
            this.btn_xuatexcel.Click += new System.EventHandler(this.btn_xuatexcel_Click);
            // 
            // btn_timkiem
            // 
            this.btn_timkiem.Image = global::diem.Properties.Resources.icons8_search_24;
            this.btn_timkiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_timkiem.Location = new System.Drawing.Point(94, 17);
            this.btn_timkiem.Name = "btn_timkiem";
            this.btn_timkiem.Size = new System.Drawing.Size(130, 40);
            this.btn_timkiem.TabIndex = 5;
            this.btn_timkiem.Text = "Tìm kiếm";
            this.btn_timkiem.UseVisualStyleBackColor = true;
            this.btn_timkiem.Click += new System.EventHandler(this.btn_timkiem_Click);
            // 
            // btn_nhapexcel
            // 
            this.btn_nhapexcel.Image = global::diem.Properties.Resources.icons8_microsoft_excel_24;
            this.btn_nhapexcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_nhapexcel.Location = new System.Drawing.Point(1030, 17);
            this.btn_nhapexcel.Name = "btn_nhapexcel";
            this.btn_nhapexcel.Size = new System.Drawing.Size(130, 40);
            this.btn_nhapexcel.TabIndex = 6;
            this.btn_nhapexcel.Text = "Nhập Excel";
            this.btn_nhapexcel.UseVisualStyleBackColor = true;
            this.btn_nhapexcel.Click += new System.EventHandler(this.btn_nhapexcel_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_timkiem);
            this.panel1.Controls.Add(this.txt_timkiem);
            this.panel1.Controls.Add(this.txt_timkiem2);
            this.panel1.Controls.Add(this.btn_nhapexcel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 50);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1182, 70);
            this.panel1.TabIndex = 15;
            // 
            // txt_timkiem
            // 
            this.txt_timkiem.ForeColor = System.Drawing.Color.Gray;
            this.txt_timkiem.Location = new System.Drawing.Point(247, 26);
            this.txt_timkiem.Name = "txt_timkiem";
            this.txt_timkiem.Size = new System.Drawing.Size(130, 22);
            this.txt_timkiem.TabIndex = 6;
            this.txt_timkiem.Text = "Nhập mã";
            this.txt_timkiem.Enter += new System.EventHandler(this.txt_timkiem_Enter);
            this.txt_timkiem.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_timkiem_KeyPress);
            this.txt_timkiem.Leave += new System.EventHandler(this.txt_timkiem_Leave);
            // 
            // txt_timkiem2
            // 
            this.txt_timkiem2.ForeColor = System.Drawing.Color.Gray;
            this.txt_timkiem2.Location = new System.Drawing.Point(395, 26);
            this.txt_timkiem2.Name = "txt_timkiem2";
            this.txt_timkiem2.Size = new System.Drawing.Size(130, 22);
            this.txt_timkiem2.TabIndex = 7;
            this.txt_timkiem2.Text = "Nhập tên";
            this.txt_timkiem2.Enter += new System.EventHandler(this.txt_timkiem2_Enter);
            this.txt_timkiem2.Leave += new System.EventHandler(this.txt_timkiem2_Leave);
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1182, 50);
            this.label1.TabIndex = 14;
            this.label1.Text = "Quản Lý Phòng Học";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_them
            // 
            this.btn_them.Image = global::diem.Properties.Resources.icons8_add_24;
            this.btn_them.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_them.Location = new System.Drawing.Point(87, 28);
            this.btn_them.Name = "btn_them";
            this.btn_them.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btn_them.Size = new System.Drawing.Size(130, 40);
            this.btn_them.TabIndex = 7;
            this.btn_them.Text = "Thêm";
            this.btn_them.UseVisualStyleBackColor = true;
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // txt_soluong
            // 
            this.txt_soluong.Location = new System.Drawing.Point(983, 62);
            this.txt_soluong.Name = "txt_soluong";
            this.txt_soluong.Size = new System.Drawing.Size(100, 22);
            this.txt_soluong.TabIndex = 10;
            this.txt_soluong.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_soluong_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(877, 65);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Số chỗ ngồi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(490, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Tên phòng học";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(82, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Mã phòng học";
            // 
            // txt_tenphonghoc
            // 
            this.txt_tenphonghoc.Location = new System.Drawing.Point(613, 62);
            this.txt_tenphonghoc.Name = "txt_tenphonghoc";
            this.txt_tenphonghoc.Size = new System.Drawing.Size(100, 22);
            this.txt_tenphonghoc.TabIndex = 1;
            // 
            // txt_maphonghoc
            // 
            this.txt_maphonghoc.Location = new System.Drawing.Point(205, 62);
            this.txt_maphonghoc.Name = "txt_maphonghoc";
            this.txt_maphonghoc.Size = new System.Drawing.Size(100, 22);
            this.txt_maphonghoc.TabIndex = 0;
            this.txt_maphonghoc.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_maphonghoc_KeyPress);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txt_soluong);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.txt_tenphonghoc);
            this.groupBox3.Controls.Add(this.txt_maphonghoc);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox3.Location = new System.Drawing.Point(0, 432);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1182, 180);
            this.groupBox3.TabIndex = 12;
            this.groupBox3.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_thoat);
            this.groupBox2.Controls.Add(this.btn_trang);
            this.groupBox2.Controls.Add(this.btn_xoa);
            this.groupBox2.Controls.Add(this.btn_sua);
            this.groupBox2.Controls.Add(this.btn_them);
            this.groupBox2.Controls.Add(this.btn_xuatexcel);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox2.Location = new System.Drawing.Point(0, 612);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1182, 80);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Tác vụ";
            // 
            // dgvphonghoc
            // 
            this.dgvphonghoc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvphonghoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvphonghoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvphonghoc.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.maphonghoc,
            this.tenphong,
            this.soluongchongoi});
            this.dgvphonghoc.Location = new System.Drawing.Point(3, 126);
            this.dgvphonghoc.Name = "dgvphonghoc";
            this.dgvphonghoc.RowHeadersWidth = 51;
            this.dgvphonghoc.RowTemplate.Height = 24;
            this.dgvphonghoc.Size = new System.Drawing.Size(1176, 300);
            this.dgvphonghoc.TabIndex = 13;
            this.dgvphonghoc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvphonghoc_CellClick);
            // 
            // maphonghoc
            // 
            this.maphonghoc.DataPropertyName = "maphonghoc";
            this.maphonghoc.HeaderText = "Mã phòng học";
            this.maphonghoc.MinimumWidth = 6;
            this.maphonghoc.Name = "maphonghoc";
            // 
            // tenphong
            // 
            this.tenphong.DataPropertyName = "tenphong";
            this.tenphong.HeaderText = "Tên phòng học";
            this.tenphong.MinimumWidth = 6;
            this.tenphong.Name = "tenphong";
            // 
            // soluongchongoi
            // 
            this.soluongchongoi.DataPropertyName = "soluongchongoi";
            this.soluongchongoi.HeaderText = "Số chỗ ngồi";
            this.soluongchongoi.MinimumWidth = 6;
            this.soluongchongoi.Name = "soluongchongoi";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // phonghoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dgvphonghoc);
            this.Name = "phonghoc";
            this.Size = new System.Drawing.Size(1182, 692);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvphonghoc)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_thoat;
        private System.Windows.Forms.Button btn_trang;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.Button btn_xuatexcel;
        private System.Windows.Forms.Button btn_timkiem;
        private System.Windows.Forms.Button btn_nhapexcel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txt_timkiem;
        private System.Windows.Forms.TextBox txt_timkiem2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.TextBox txt_soluong;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_tenphonghoc;
        private System.Windows.Forms.TextBox txt_maphonghoc;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvphonghoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn maphonghoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenphong;
        private System.Windows.Forms.DataGridViewTextBoxColumn soluongchongoi;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}
