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
    public partial class Form1 : Form
    {
        public delegate void ThemSinhVienHandler(SinhVien sv);
        public event ThemSinhVienHandler OnThemSinhVien;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string mssv = txtMSSV.Text.Trim();
            string ten = txtTenSV.Text.Trim();
            string khoa = cmbKhoa.SelectedItem.ToString();
            string diemStr = txtDTB.Text.Trim();

            if (mssv == "" || ten == "" || diemStr == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            if (!double.TryParse(diemStr, out double dtb) || dtb < 0 || dtb > 10)
            {
                MessageBox.Show("Điểm trung bình phải là số từ 0 - 10!", "Thông báo");
                return;
            }

            // Tạo sinh viên mới
            SinhVien svMoi = new SinhVien(mssv, ten, khoa, dtb);

            // Gọi event, truyền sinh viên về Form2
            OnThemSinhVien?.Invoke(svMoi);

            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo");
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKhoa.Items.Add("Công nghệ thông tin");
            cmbKhoa.Items.Add("Ngôn ngữ Anh");
            cmbKhoa.Items.Add("Quản trị kinh doanh");
            cmbKhoa.SelectedIndex = 0;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtMSSV_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMSSV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; 
            }

           
            TextBox txt = sender as TextBox;
            if (!char.IsControl(e.KeyChar) && txt.Text.Length >= 10)
            {
                e.Handled = true; 
            }
        }

        private void txtTenSV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; // chặn ký tự không hợp lệ
            }
 
            TextBox txt = sender as TextBox;
            if (e.KeyChar == ' ' && txt.Text.EndsWith(" "))
            {
                e.Handled = true;
            }
        }
    }
   }

