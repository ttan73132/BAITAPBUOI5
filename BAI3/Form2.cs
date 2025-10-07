using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BAI3
{
    public partial class Form2 : Form
    {
                public static List<SinhVien> danhSach = new List<SinhVien>();

        public Form2()
        {
            InitializeComponent();
        }

        // Hàm hiển thị danh sách ra DataGridView
        public void HienThiDanhSach(List<SinhVien> ds)
        {
            dgvSinhVien.Rows.Clear();
            int stt = 1;
            foreach (var sv in ds)
            {
                dgvSinhVien.Rows.Add(stt++, sv.MSSV, sv.TenSV, sv.Khoa, sv.DTB);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            HienThiDanhSach(danhSach);
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            thêmMớiToolStripMenuItem_Click(sender, e);
        }

        private void chứcNăngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void thêmMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();

            // Đăng ký sự kiện
            f.OnThemSinhVien += (svMoi) =>
            {
                // Kiểm tra trùng MSSV
                if (danhSach.Any(sv => sv.MSSV == svMoi.MSSV))
                {
                    MessageBox.Show("Mã số sinh viên đã tồn tại!", "Thông báo");
                    return;
                }

                // Thêm vào danh sách
                danhSach.Add(svMoi);
                HienThiDanhSach(danhSach);
            };

            f.ShowDialog();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {

        }

        private void dvgSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripTextBox1_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = toolStripTextBox1.Text.ToLower();
            var ketQua = danhSach.Where(sv => sv.TenSV.ToLower().Contains(tuKhoa)).ToList();
                 HienThiDanhSach(ketQua);
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
