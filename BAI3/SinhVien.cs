using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAI3
{
    public class SinhVien
    {
        public string MSSV { get; set; }
        public string TenSV { get; set; }
        public string Khoa { get; set; }
        public double DTB { get; set; }

        public SinhVien(string mssv, string ten, string khoa, double dtb)
        {
            MSSV = mssv;
            TenSV = ten;
            Khoa = khoa;
            DTB = dtb;
        }
    }
}
