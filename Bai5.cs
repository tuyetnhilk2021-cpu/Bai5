using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03
{
    public partial class Form1 : Form
    {
        string currentFile = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Load tất cả font vào ComboBox
            InstalledFontCollection fonts = new InstalledFontCollection();
            foreach (FontFamily f in fonts.Families)
                cmbFonts.Items.Add(f.Name);

            // 2. Load size
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int s in sizes)
                cmbSizes.Items.Add(s);

            // 3. Set mặc định
            cmbFonts.Text = "Tahoma";
            cmbSizes.Text = "14";
            richText.Font = new Font("Tahoma", 14);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            richText.Clear();
            cmbFonts.Text = "Tahoma";
            cmbSizes.Text = "14";
            richText.Font = new Font("Tahoma", 14);
            currentFile = "";
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Rich Text (*.rtf)|*.rtf|Text File (*.txt)|*.txt";

            if (open.ShowDialog() == DialogResult.OK)
            {
                if (open.FileName.EndsWith(".txt"))
                    richText.LoadFile(open.FileName, RichTextBoxStreamType.PlainText);
                else
                    richText.LoadFile(open.FileName);

                currentFile = open.FileName;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentFile == "")
            {
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "Rich Text (*.rtf)|*.rtf";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    richText.SaveFile(save.FileName);
                    currentFile = save.FileName;
                    MessageBox.Show("Đã lưu thành công!");
                }
            }
            else
            {
                richText.SaveFile(currentFile);
                MessageBox.Show("Đã lưu nội dung vào file cũ!");
            }
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            Font current = richText.SelectionFont;
            Font newFont;

            if (current.Bold)
                newFont = new Font(current, current.Style & ~FontStyle.Bold);
            else
                newFont = new Font(current, current.Style | FontStyle.Bold);

            richText.SelectionFont = newFont;
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null)
            {
                Font currentFont = richText.SelectionFont;
                FontStyle newStyle;

                // Nếu font hiện tại đã có Italic → bỏ Italic
                if (currentFont.Italic)
                {
                    newStyle = currentFont.Style & ~FontStyle.Italic;
                }
                else
                {
                    newStyle = currentFont.Style | FontStyle.Italic;
                }

                richText.SelectionFont = new Font(currentFont, newStyle);
            }
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null)
            {
                Font currentFont = richText.SelectionFont;
                FontStyle newStyle;

                // Nếu font hiện tại đã có Underline → bỏ Underline
                if (currentFont.Underline)
                {
                    newStyle = currentFont.Style & ~FontStyle.Underline;
                }
                else
                {
                    newStyle = currentFont.Style | FontStyle.Underline;
                }

                richText.SelectionFont = new Font(currentFont, newStyle);
            }
        }

        private void cmbFonts_Click(object sender, EventArgs e)
        {
            richText.SelectionFont = new Font(cmbFonts.Text, float.Parse(cmbSizes.Text));
        }

        private void cmbSizes_Click(object sender, EventArgs e)
        {
            richText.SelectionFont = new Font(cmbFonts.Text, float.Parse(cmbSizes.Text));
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richText.ForeColor = fontDlg.Color;
                richText.Font = fontDlg.Font;
            }
        }

        private void richText_TextChanged(object sender, EventArgs e)
        {
            string txt = richText.Text.Trim();

            int words = txt == "" ? 0 : txt.Split(new char[] { ' ', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            richText.Clear();
            cmbFonts.Text = "Tahoma";
            cmbSizes.Text = "14";
            richText.Font = new Font("Tahoma", 14);
            currentFile = "";
        }

        private void lưuNộiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
             if (currentFile == "")
            {
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "Rich Text (*.rtf)|*.rtf";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    richText.SaveFile(save.FileName);
                    currentFile = save.FileName;
                    MessageBox.Show("Đã lưu thành công!");
                }
            }
            else
            {
                richText.SaveFile(currentFile);
                MessageBox.Show("Đã lưu nội dung vào file cũ!");
            }
        }
    }
}

