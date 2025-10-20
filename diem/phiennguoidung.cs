using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace diem
{
    class phiennguoidung
    {
        private static phiennguoidung instance;
        public string taikhoan { get; private set; }
        public string quyen { get; private set; }  // Nếu có phân quyền
        public string trangthai { get; private set; }  // Nếu có phân quyền

        private phiennguoidung() { }

        public static phiennguoidung Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new phiennguoidung();
                }
                return instance;
            }
        }

        public void SetUser(string taikhoan, string quyen, string trangthai)
        {
            this.taikhoan = taikhoan;
            this.quyen = quyen;
            this.trangthai = trangthai;
        }

        public void Clear()
        {
            this.taikhoan = null;
            this.quyen = null;
            this.trangthai = null;
        }
    }
}
