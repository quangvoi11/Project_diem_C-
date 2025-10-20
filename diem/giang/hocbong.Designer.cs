namespace diem.giang
{
    partial class hocbong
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
            this.btn_xuatexcel = new System.Windows.Forms.Button();
            this.cbo_xeploai = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbo_nganh = new System.Windows.Forms.ComboBox();
            this.cbo_khoahoc = new System.Windows.Forms.ComboBox();
            this.cbo_hocky = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_xuatexcel
            // 
            this.btn_xuatexcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_xuatexcel.Image = global::diem.Properties.Resources.icons8_export_pdf_24;
            this.btn_xuatexcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_xuatexcel.Location = new System.Drawing.Point(1122, 574);
            this.btn_xuatexcel.Margin = new System.Windows.Forms.Padding(10);
            this.btn_xuatexcel.Name = "btn_xuatexcel";
            this.btn_xuatexcel.Size = new System.Drawing.Size(130, 40);
            this.btn_xuatexcel.TabIndex = 33;
            this.btn_xuatexcel.Text = "Xuất PDF";
            this.btn_xuatexcel.UseVisualStyleBackColor = true;
            this.btn_xuatexcel.Click += new System.EventHandler(this.btn_xuatexcel_Click);
            // 
            // cbo_xeploai
            // 
            this.cbo_xeploai.FormattingEnabled = true;
            this.cbo_xeploai.Items.AddRange(new object[] {
            "---Xếp loại---",
            "Xuất sắc",
            "Giỏi",
            "Khá",
            "Trung bình"});
            this.cbo_xeploai.Location = new System.Drawing.Point(998, 25);
            this.cbo_xeploai.Name = "cbo_xeploai";
            this.cbo_xeploai.Size = new System.Drawing.Size(130, 24);
            this.cbo_xeploai.TabIndex = 4;
            this.cbo_xeploai.Text = "---Xếp loại---";
            this.cbo_xeploai.SelectedIndexChanged += new System.EventHandler(this.cbo_xeploai_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbo_xeploai);
            this.panel1.Controls.Add(this.cbo_nganh);
            this.panel1.Controls.Add(this.cbo_khoahoc);
            this.panel1.Controls.Add(this.cbo_hocky);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 50);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1262, 70);
            this.panel1.TabIndex = 32;
            // 
            // cbo_nganh
            // 
            this.cbo_nganh.FormattingEnabled = true;
            this.cbo_nganh.Location = new System.Drawing.Point(143, 25);
            this.cbo_nganh.Name = "cbo_nganh";
            this.cbo_nganh.Size = new System.Drawing.Size(130, 24);
            this.cbo_nganh.TabIndex = 3;
            this.cbo_nganh.SelectedIndexChanged += new System.EventHandler(this.cbo_nganh_SelectedIndexChanged);
            // 
            // cbo_khoahoc
            // 
            this.cbo_khoahoc.FormattingEnabled = true;
            this.cbo_khoahoc.Location = new System.Drawing.Point(428, 25);
            this.cbo_khoahoc.Name = "cbo_khoahoc";
            this.cbo_khoahoc.Size = new System.Drawing.Size(130, 24);
            this.cbo_khoahoc.TabIndex = 2;
            this.cbo_khoahoc.SelectedIndexChanged += new System.EventHandler(this.cbo_khoahoc_SelectedIndexChanged);
            // 
            // cbo_hocky
            // 
            this.cbo_hocky.FormattingEnabled = true;
            this.cbo_hocky.Location = new System.Drawing.Point(713, 25);
            this.cbo_hocky.Name = "cbo_hocky";
            this.cbo_hocky.Size = new System.Drawing.Size(130, 24);
            this.cbo_hocky.TabIndex = 1;
            this.cbo_hocky.SelectedIndexChanged += new System.EventHandler(this.cbo_hocky_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1262, 50);
            this.label1.TabIndex = 31;
            this.label1.Text = "Học Bổng";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 130);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1256, 431);
            this.dataGridView1.TabIndex = 30;
            // 
            // hocbong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btn_xuatexcel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "hocbong";
            this.Size = new System.Drawing.Size(1262, 618);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_xuatexcel;
        private System.Windows.Forms.ComboBox cbo_xeploai;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cbo_nganh;
        private System.Windows.Forms.ComboBox cbo_khoahoc;
        private System.Windows.Forms.ComboBox cbo_hocky;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
