using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace diem.quang
{
    public class ModernComboBox : ComboBox
    {
        // Màu sắc tùy chỉnh - SẶC SỠ HƠN
        private Color borderColor = Color.FromArgb(255, 87, 34);      // Cam đậm
        private Color buttonColor = Color.FromArgb(156, 39, 176);     // Tím sáng
        private Color borderFocusColor = Color.FromArgb(233, 30, 99); // Hồng đậm
        private Color backgroundColor = Color.FromArgb(255, 245, 230); // Vàng kem nhạt
        private int borderSize = 2;
        private int borderRadius = 8;

        // Properties để có thể thay đổi từ Properties Window
        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; this.Invalidate(); }
        }

        public Color ButtonColor
        {
            get { return buttonColor; }
            set { buttonColor = value; this.Invalidate(); }
        }

        public Color BorderFocusColor
        {
            get { return borderFocusColor; }
            set { borderFocusColor = value; }
        }

        public Color BackgroundColor
        {
            get { return backgroundColor; }
            set { backgroundColor = value; this.Invalidate(); }
        }

        public int BorderSize
        {
            get { return borderSize; }
            set { borderSize = value; this.Invalidate(); }
        }

        public int BorderRadius
        {
            get { return borderRadius; }
            set
            {
                if (value >= 0)
                {
                    borderRadius = value;
                    this.Invalidate();
                }
            }
        }

        // Constructor
        public ModernComboBox()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.ForeColor = Color.FromArgb(230, 81, 0); // Cam đậm cho text
            this.BackColor = backgroundColor;
        }

        // Override OnPaint để vẽ lại ComboBox
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Vùng ComboBox
            Rectangle rectComboBox = new Rectangle(0, 0, this.Width, this.Height);
            Rectangle rectButton = new Rectangle(this.Width - 40, 0, 40, this.Height);
            Rectangle rectText = new Rectangle(borderSize + 5, 0, this.Width - 45 - borderSize, this.Height);

            // Màu viền (focus hoặc bình thường)
            Color currentBorderColor = this.Focused ? borderFocusColor : borderColor;

            // Vẽ background
            using (SolidBrush brushBg = new SolidBrush(backgroundColor))
            {
                g.FillRoundedRectangle(brushBg, rectComboBox, borderRadius);
            }

            // Vẽ button (mũi tên)
            using (SolidBrush brushButton = new SolidBrush(buttonColor))
            {
                g.FillRoundedRectangle(brushButton, rectButton, borderRadius, false, true, false, true);
            }

            // Vẽ icon mũi tên xuống
            using (SolidBrush brushArrow = new SolidBrush(Color.White))
            {
                Point[] arrow = new Point[]
                {
                    new Point(this.Width - 25, this.Height / 2 - 3),
                    new Point(this.Width - 15, this.Height / 2 - 3),
                    new Point(this.Width - 20, this.Height / 2 + 3)
                };
                g.FillPolygon(brushArrow, arrow);
            }

            // Vẽ text
            using (SolidBrush brushText = new SolidBrush(this.ForeColor))
            {
                StringFormat sf = new StringFormat
                {
                    LineAlignment = StringAlignment.Center,
                    Alignment = StringAlignment.Near
                };
                g.DrawString(this.Text, this.Font, brushText, rectText, sf);
            }

            // Vẽ border
            using (Pen penBorder = new Pen(currentBorderColor, borderSize))
            {
                penBorder.Alignment = PenAlignment.Inset;
                g.DrawRoundedRectangle(penBorder, rectComboBox, borderRadius);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Height = 35; // Chiều cao cố định
        }

        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            this.Invalidate();
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            this.Invalidate();
        }
    }

    // ===== EXTENSION METHODS ĐỂ VẼ HÌNH TRÒN =====
    public static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(this Graphics g, Brush brush, Rectangle rect, int radius,
            bool topLeft = true, bool topRight = true, bool bottomLeft = true, bool bottomRight = true)
        {
            using (GraphicsPath path = GetRoundedRectanglePath(rect, radius, topLeft, topRight, bottomLeft, bottomRight))
            {
                g.FillPath(brush, path);
            }
        }

        public static void DrawRoundedRectangle(this Graphics g, Pen pen, Rectangle rect, int radius)
        {
            using (GraphicsPath path = GetRoundedRectanglePath(rect, radius))
            {
                g.DrawPath(pen, path);
            }
        }

        private static GraphicsPath GetRoundedRectanglePath(Rectangle rect, int radius,
            bool topLeft = true, bool topRight = true, bool bottomLeft = true, bool bottomRight = true)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            Rectangle arcTL = new Rectangle(rect.Location, new Size(diameter, diameter));
            Rectangle arcTR = new Rectangle(new Point(rect.Right - diameter - 1, rect.Top), new Size(diameter, diameter));
            Rectangle arcBL = new Rectangle(new Point(rect.Left, rect.Bottom - diameter - 1), new Size(diameter, diameter));
            Rectangle arcBR = new Rectangle(new Point(rect.Right - diameter - 1, rect.Bottom - diameter - 1), new Size(diameter, diameter));

            // Top-left corner
            if (topLeft)
                path.AddArc(arcTL, 180, 90);
            else
                path.AddLine(rect.Left, rect.Top, rect.Left, rect.Top);

            // Top edge
            path.AddLine(rect.Left + (topLeft ? radius : 0), rect.Top, rect.Right - (topRight ? radius : 0), rect.Top);

            // Top-right corner
            if (topRight)
                path.AddArc(arcTR, 270, 90);
            else
                path.AddLine(rect.Right, rect.Top, rect.Right, rect.Top);

            // Right edge
            path.AddLine(rect.Right, rect.Top + (topRight ? radius : 0), rect.Right, rect.Bottom - (bottomRight ? radius : 0));

            // Bottom-right corner
            if (bottomRight)
                path.AddArc(arcBR, 0, 90);
            else
                path.AddLine(rect.Right, rect.Bottom, rect.Right, rect.Bottom);

            // Bottom edge
            path.AddLine(rect.Right - (bottomRight ? radius : 0), rect.Bottom, rect.Left + (bottomLeft ? radius : 0), rect.Bottom);

            // Bottom-left corner
            if (bottomLeft)
                path.AddArc(arcBL, 90, 90);
            else
                path.AddLine(rect.Left, rect.Bottom, rect.Left, rect.Bottom);

            // Left edge
            path.AddLine(rect.Left, rect.Bottom - (bottomLeft ? radius : 0), rect.Left, rect.Top + (topLeft ? radius : 0));

            path.CloseFigure();
            return path;
        }
    }
}