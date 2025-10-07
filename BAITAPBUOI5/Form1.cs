using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BAITAPBUOI5
{
    public partial class Form1 : Form
    {
        private string currentFile = "";   
        private static int openForms = 0;
        private int lastSelectionStart = 0;
        private int lastSelectionLength = 0;

        public Form1()
        {
            InitializeComponent();
            openForms++;
            this.Text = "Soạn Thảo Văn Bản " + openForms;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // --- Font ---
            var fontAuto = new AutoCompleteStringCollection();
            toolStripComboBox1.Items.Clear();
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                toolStripComboBox1.Items.Add(font.Name);
                fontAuto.Add(font.Name);
            }
            toolStripComboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            toolStripComboBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
            toolStripComboBox1.AutoCompleteCustomSource = fontAuto;

            // --- Size ---
            List<int> listSize = new List<int>
            { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            var sizeAuto = new AutoCompleteStringCollection();
            toolStripComboBox2.Items.Clear();
            foreach (var s in listSize)
            {
                toolStripComboBox2.Items.Add(s.ToString());
                sizeAuto.Add(s.ToString());
            }
            toolStripComboBox2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            toolStripComboBox2.AutoCompleteSource = AutoCompleteSource.CustomSource;
            toolStripComboBox2.AutoCompleteCustomSource = sizeAuto;

            // --- Giá trị mặc định ---
            toolStripComboBox1.Text = "Tahoma";
            toolStripComboBox2.Text = "14";
            richTextBox1.Font = new Font("Tahoma", 14);

            // --- Gán sự kiện ---
            toolStripComboBox1.SelectedIndexChanged += toolStripComboBox1_SelectedIndexChanged;
            toolStripComboBox2.SelectedIndexChanged += toolStripComboBox2_SelectedIndexChanged;

            // 🩵 Gắn sự kiện MouseDown để giữ vùng chọn khi click
            toolStripComboBox1.MouseDown += toolStripComboBox1_MouseDown;
            toolStripComboBox2.MouseDown += toolStripComboBox2_MouseDown;
            richTextBox1.SelectionChanged += richTextBox1_SelectionChanged;
        }

        //Tạo văn bản mới
        private void tạoVănBảnMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 newForm = new Form1();
            newForm.FormClosed += Program.OnFormClosed;
            newForm.Show();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            tạoVănBảnMớiToolStripMenuItem_Click(sender, e);

        }

        // Mở tập tin
        private void mởTệpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Rich Text Format|*.rtf|Text Files|*.txt|All Files|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string ext = Path.GetExtension(ofd.FileName);
                if (ext.ToLower() == ".rtf")
                    richTextBox1.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                else
                    richTextBox1.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText);

                currentFile = ofd.FileName; // lưu tên file hiện tại
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            lưuNôiDungVănBảnToolStripMenuItem_Click(sender, e);
        }

      
        private void lưuNôiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFile)) 
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Rich Text Format|*.rtf|Text Files|*.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string ext = Path.GetExtension(sfd.FileName);
                    if (ext.ToLower() == ".rtf")
                        richTextBox1.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                    else
                        richTextBox1.SaveFile(sfd.FileName, RichTextBoxStreamType.PlainText);

                    currentFile = sfd.FileName;
                    MessageBox.Show("Lưu văn bản thành công!", "Thông báo");
                }
            }
            else 
            {
                string ext = Path.GetExtension(currentFile);
                if (ext.ToLower() == ".rtf")
                    richTextBox1.SaveFile(currentFile, RichTextBoxStreamType.RichText);
                else
                    richTextBox1.SaveFile(currentFile, RichTextBoxStreamType.PlainText);

                MessageBox.Show("Lưu văn bản thành công!", "Thông báo");
            }
        }
        //Định dạng chữ: Bold, Italic, Underline
        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
            FontStyle newFontStyle = currentFont.Style;

            if (btnb.Checked)
                newFontStyle |= FontStyle.Bold;
            else
                newFontStyle &= ~FontStyle.Bold;

            richTextBox1.SelectionFont = new Font(currentFont, newFontStyle);
        }
        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
            FontStyle newFontStyle = currentFont.Style;

            if (btnn.Checked)
                newFontStyle |= FontStyle.Italic;
            else
                newFontStyle &= ~FontStyle.Italic;

            richTextBox1.SelectionFont = new Font(currentFont, newFontStyle);
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
            FontStyle newFontStyle = currentFont.Style;

            if (btng.Checked)
                newFontStyle |= FontStyle.Underline;
            else
                newFontStyle &= ~FontStyle.Underline;

            richTextBox1.SelectionFont = new Font(currentFont, newFontStyle);

        }
        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dinhDangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richTextBox1.SelectionColor = fontDlg.Color;
                richTextBox1.SelectionFont = fontDlg.Font;
            }
        }

        private void toolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (toolStripComboBox1.SelectedItem == null) return;

            // lưu vị trí để khôi phục sau khi đổi
            int selStart = richTextBox1.SelectionStart;
            int selLength = richTextBox1.SelectionLength;

            Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
            string newFontName = toolStripComboBox1.SelectedItem.ToString();
            float currentSize = currentFont.Size;
            FontStyle currentStyle = currentFont.Style;

            if (selLength > 0)
                richTextBox1.SelectionFont = new Font(newFontName, currentSize, currentStyle);
            else
                richTextBox1.Font = new Font(newFontName, currentSize, currentStyle);

            // khôi phục selection (giữ highlighted)
            richTextBox1.Select(selStart, selLength);
        }

        private void toolStripComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(toolStripComboBox2.SelectedItem?.ToString(), out float newSize))
                return;

            int selStart = richTextBox1.SelectionStart;
            int selLength = richTextBox1.SelectionLength;

            Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
            string currentFontName = currentFont.FontFamily.Name;
            FontStyle currentStyle = currentFont.Style;

            if (selLength > 0)
                richTextBox1.SelectionFont = new Font(currentFontName, newSize, currentStyle);
            else
                richTextBox1.Font = new Font(currentFontName, newSize, currentStyle);

            richTextBox1.Select(selStart, selLength);
        }
        

        private void toolStripComboBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string fontName = toolStripComboBox1.Text;
                float fontSize = richTextBox1.SelectionFont?.Size ?? 14;
                richTextBox1.SelectionFont = new Font(fontName, fontSize);
            }
            catch { }
        }

        private void toolStripComboBox2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (float.TryParse(toolStripComboBox2.Text, out float fontSize))
                {
                    string fontName = richTextBox1.SelectionFont?.FontFamily.Name ?? "Tahoma";
                    richTextBox1.SelectionFont = new Font(fontName, fontSize);
                }
            }
            catch { }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            mởTệpTinToolStripMenuItem_Click(sender,e);
        }

       

        private void richTextBox1_SelectionChanged(object sender, EventArgs e)
        {
            lastSelectionStart = richTextBox1.SelectionStart;
            lastSelectionLength = richTextBox1.SelectionLength;
        }

        private void toolStripComboBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (lastSelectionLength > 0)
                richTextBox1.Select(lastSelectionStart, lastSelectionLength);
           
        }

        private void toolStripComboBox2_MouseDown(object sender, MouseEventArgs e)
        {
            // Giữ lại vùng chọn khi click vào combobox
            if (lastSelectionLength > 0)
                richTextBox1.Select(lastSelectionStart, lastSelectionLength);
            
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolStripComboBox1_DropDown(object sender, EventArgs e)
        {
          
        }

        private void toolStripComboBox2_DropDown(object sender, EventArgs e)
        {
           
        }

        private void SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
