using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ToolDrawMapKPAH
{
    public partial class RenameForm : Form
    {
        public RenameForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private Form form;
        private Panel panel;
        private Label close;
        private TextBox text;
        private Label label;
        private Label nameForm;

        private string startName;

        private string endName;
        private void label6_Click(object sender, EventArgs e)
        {
            new_form("StartName");
        }

        private void new_form(string name)
        {
            form = new Form();
            form.Name = name;
            form.Size = new Size(200, 110);
            form.FormBorderStyle = FormBorderStyle.None;
            form.BackColor = Color.White;

            panel = new Panel();
            panel.Size = new Size(200, 30);
            panel.Location = new Point(0, 0);
            panel.MouseDown += panel2_MouseDown;
            panel.MouseUp += panel2_MouseUp;
            panel.MouseMove += panel2_MouseMove;

            nameForm = new Label();
            nameForm.Text = name;
            nameForm.Location = new Point(0, 0);
            nameForm.AutoSize = false;
            nameForm.ForeColor = Color.Black;
            nameForm.Size = new Size(100, 30);
            nameForm.TextAlign = ContentAlignment.MiddleLeft;


            close = new Label();
            close.BackColor = Color.White;
            close.AutoSize = false;
            close.Size = new Size(30, 30);
            close.ForeColor = Color.Black;
            close.BorderStyle = BorderStyle.FixedSingle;
            close.Location = new Point(170, 0);
            close.TextAlign = ContentAlignment.MiddleCenter;
            close.Text = "X";
            close.Click += Close_Click;
            close.MouseMove += close_MouseMove;
            close.MouseLeave += close_MouseLeave;

            panel.Controls.Add(nameForm);
            panel.Controls.Add(close);

            text = new TextBox();
            text.Size = new Size(180, 22);
            text.Location = new Point(10, 40);

            label = new Label();
            label.BackColor = Color.White;
            label.AutoSize = false;
            label.Size = new Size(180, 30);
            label.ForeColor = Color.Black;
            label.BorderStyle = BorderStyle.FixedSingle;
            label.Location = new Point(10, 70);
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Text = "Rename";
            label.Click += Label_Click;
            label.MouseMove += label_MouseMove;
            label.MouseLeave += label_MouseLeave;

            form.Controls.Add(panel);
            form.Controls.Add(text);
            form.Controls.Add(label);
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Show();
        }

        private void Label_Click(object sender, EventArgs e)
        {
            if (form.Name == "StartName")
            {
                startName = text.Text;
                endName = "";
            }
            else
            {
                startName = "";
                endName = text.Text;
            }
            rename();
        }

        private void rename()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = true;
            openFileDialog.Filter = "PNG Files|*.png";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string path in openFileDialog.FileNames)
                {
                    string directory = Path.GetDirectoryName(path);
                    string originalFileName = Path.GetFileNameWithoutExtension(path);
                    string newFileName = $"{startName}{originalFileName}{endName}.png";
                    string newPath = Path.Combine(directory, newFileName);

                    // Check if a file with the new name already exists
                    if (File.Exists(newPath))
                    {
                        MessageBox.Show($"File {newFileName} already exists in the directory {directory}. Skipping rename.");
                    }
                    else
                    {
                        File.Move(path, newPath);
                    }
                }

                MessageBox.Show("Done!");
            }
        }

        private void Close_Click(object sender, EventArgs e)
        {
            form.Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            new_form("EndName");
        }

        private void label5_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại chọn file
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = true;
            openFileDialog.Filter = "All Files|*.*";

            // Nếu người dùng chọn file
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Đọc giá trị từ textBox1 và textBox2
                string textToReplace = textBox1.Text;
                string replacementText = textBox2.Text;

                // Duyệt qua từng file được chọn
                foreach (string path in openFileDialog.FileNames)
                {
                    string directory = Path.GetDirectoryName(path);
                    string originalFileName = Path.GetFileNameWithoutExtension(path);
                    string extension = Path.GetExtension(path);

                    // Thay thế chuỗi trong tên file
                    string newFileName = originalFileName.Replace(textToReplace, replacementText) + extension;
                    string newPath = Path.Combine(directory, newFileName);

                    // Kiểm tra nếu file với tên mới đã tồn tại
                    if (File.Exists(newPath))
                    {
                        MessageBox.Show($"File {newFileName} đã tồn tại trong thư mục {directory}. Bỏ qua đổi tên.");
                    }
                    else
                    {
                        File.Move(path, newPath);
                    }
                }

                MessageBox.Show("Done!");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        public void label_MouseMove(object sender, MouseEventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                label.BackColor = System.Drawing.Color.Black;
                label.ForeColor = System.Drawing.Color.White;
            }
        }

        public void label_MouseLeave(object sender, EventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                label.BackColor = System.Drawing.Color.White;
                label.ForeColor = System.Drawing.Color.Black;
            }
        }

        public void minisize_MouseLeave(object sender, EventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                label.BackColor = System.Drawing.Color.White;
                label.ForeColor = System.Drawing.Color.Black;
            }
        }

        public void minisize_MouseMove(object sender, MouseEventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                label.BackColor = System.Drawing.Color.LightSkyBlue;
                label.ForeColor = System.Drawing.Color.White;
            }
        }

        public void close_MouseMove(object sender, MouseEventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                label.BackColor = System.Drawing.Color.Red;
                label.ForeColor = System.Drawing.Color.White;
            }
        }

        public void close_MouseLeave(object sender, EventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                label.BackColor = System.Drawing.Color.White;
                label.ForeColor = System.Drawing.Color.Black;
            }
        }
        private bool isMouseDown = false;
        private Point lastLocation;
        private void panel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                lastLocation = e.Location;
                this.Opacity = 0.8;
            }
        }

        private void panel_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isMouseDown = false;
                this.Opacity = 1;
            }
        }

        private void panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Location = new Point(
                    (Location.X - lastLocation.X) + e.X,
                    (Location.Y - lastLocation.Y) + e.Y);

                Update();
            }
        }

        private bool isMouseDown2 = false;
        private Point lastLocation2;
        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                lastLocation2 = e.Location;
                form.Opacity = 0.8;
            }
        }

        private void panel2_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isMouseDown2 = false;
                form.Opacity = 1;
            }
        }

        private void panel2_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                form.Location = new Point(
                    (form.Location.X - lastLocation2.X) + e.X,
                    (form.Location.Y - lastLocation2.Y) + e.Y);

                Update();
            }
        }
    }
}
