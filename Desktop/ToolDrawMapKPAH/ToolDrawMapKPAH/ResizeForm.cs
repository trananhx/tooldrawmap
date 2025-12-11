using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace ToolDrawMapKPAH
{
    public partial class ResizeForm : Form
    {
        public ResizeForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void resize (double phantram, string filename)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string fileName in openFileDialog.FileNames)
                {
                    ResizeAndSaveImage(fileName, filename, phantram);
                }
                MessageBox.Show("Done");
            } 
        }

        private void ResizeAndSaveImage(string filePath, string suffix, double scaleFactor)
        {
            using (Image image = Image.FromFile(filePath))
            {
                int newWidth = (int)(image.Width * scaleFactor);
                int newHeight = (int)(image.Height * scaleFactor);

                using (Image resizedImage = new Bitmap(newWidth, newHeight))
                {
                    using (Graphics graphics = Graphics.FromImage(resizedImage))
                    {
                        graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                        graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                        graphics.DrawImage(image, 0, 0, newWidth, newHeight);
                    }

                    string directoryPath = Path.GetDirectoryName(filePath);
                    string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);

                    string newDirectoryPath = Path.Combine(directoryPath, suffix);
                    Directory.CreateDirectory(newDirectoryPath);

                    string newFilePath = Path.Combine(newDirectoryPath, fileNameWithoutExtension + ".png");
                    resizedImage.Save(newFilePath);
                }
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

        private void label4_Click_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                resize(1, "100%");
            }
            else if (radioButton2.Checked)
            {
                resize(0.75, "75%");
            }
            else if (radioButton3.Checked)
            {
                resize(0.5, "50%");
            }
            else if (radioButton4.Checked)
            {
                resize(0.25, "25%");
            }
            else if (radioButton5.Checked)
            {
                int.TryParse(textBox1.Text, out int customtext);
                resize(customtext/100, customtext + "%");
            }
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (!radioButton1.Checked)
            {
                textBox1.Enabled = true;
            } else
            {
                textBox1.Enabled = false;
            }
        }

        private void ResizeForm_Load(object sender, EventArgs e)
        {
            textBox1.Enabled = false;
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

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
