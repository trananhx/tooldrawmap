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
    public partial class reductPixel : Form
    {
        public reductPixel()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog.Multiselect = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string fileName in openFileDialog.FileNames)
                {
                    ProcessImage(fileName);
                }
                MessageBox.Show("Images processed and saved successfully!");
            }
        }

        private void ProcessImage(string imagePath)
        {
            using (Bitmap originalImage = new Bitmap(imagePath))
            {
                int pixelSize = GetSelectedPixelSize(originalImage.Width, originalImage.Height);
                Bitmap pixelatedImage = ImageProcessor.Pixelate(originalImage, pixelSize);

                string outputFolder = Path.Combine(Application.StartupPath, "ReductPixel");
                Directory.CreateDirectory(outputFolder);

                string outputFileName = Path.Combine(outputFolder,
                    Path.GetFileNameWithoutExtension(imagePath) + "_pixelated" + Path.GetExtension(imagePath));
                pixelatedImage.Save(outputFileName);
            }
        }

        private int GetSelectedPixelSize(int imageWidth, int imageHeight)
        {
            int smallestDimension = Math.Min(imageWidth/4, imageHeight/4);

            if (radioButton1.Checked) return 1; // 100% clarity, no pixelation
            if (radioButton2.Checked) return (int)(smallestDimension * 0.25); // 1% of smallest dimension
            if (radioButton3.Checked) return (int)(smallestDimension * 0.5); // 2% of smallest dimension
            if (radioButton4.Checked) return (int)(smallestDimension * 0.75); // 4% of smallest dimension
            if (radioButton5.Checked)
            {
                if (int.TryParse(textBox1.Text, out int customPercentage) && customPercentage > 0 && customPercentage <= 100)
                {
                    return (int)(smallestDimension * (customPercentage / 100.0));
                }
            }
            return 1; // Default to 100% clarity if no valid option is selected
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton5.Checked)
            {
                textBox1.Enabled = true;
            } else
            {
                textBox1.Enabled = false;
            }
        }

        private void label1_MouseMove(object sender, MouseEventArgs e)
        {
            label1.BackColor = Color.Red;
            label1.ForeColor = Color.White;
        }

        private void label1_MouseLeave(object sender, EventArgs e)
        {
            label1.BackColor = Color.FromArgb(64,64,64);
            label1.ForeColor = Color.MediumPurple;
        }

        private void label2_MouseMove(object sender, MouseEventArgs e)
        {
            label2.BackColor = Color.LightSkyBlue;
            label2.ForeColor = Color.White;
        }

        private void label2_MouseLeave(object sender, EventArgs e)
        {
            label2.BackColor = Color.White;
            label2.ForeColor = Color.MediumPurple;
        }

        private void label3_MouseMove(object sender, MouseEventArgs e)
        {
            Label label = sender as Label;

            if (label != null)
            {
                label.BackColor = Color.MediumPurple;
                label.ForeColor = Color.FromArgb(64,64,64);
            }
        }

        private void label3_MouseLeave(object sender, EventArgs e)
        {
            Label label = sender as Label;

            if (label != null)
            {
                label.ForeColor = Color.MediumPurple;
                label.BackColor = Color.White;
            }
        }
    }
    public static class ImageProcessor
    {
        public static Bitmap Pixelate(Bitmap image, int pixelateSize)
        {
            Bitmap result = new Bitmap(image.Width, image.Height);

            using (Graphics graphics = Graphics.FromImage(result))
            {
                graphics.DrawImage(image, new Rectangle(0, 0, image.Width, image.Height),
                    new Rectangle(0, 0, image.Width, image.Height), GraphicsUnit.Pixel);
            }

            for (int x = 0; x < result.Width; x += pixelateSize)
            {
                for (int y = 0; y < result.Height; y += pixelateSize)
                {
                    Color pixel = result.GetPixel(x, y);
                    int blockWidth = Math.Min(pixelateSize, result.Width - x);
                    int blockHeight = Math.Min(pixelateSize, result.Height - y);

                    for (int i = 0; i < blockWidth; i++)
                    {
                        for (int j = 0; j < blockHeight; j++)
                        {
                            result.SetPixel(x + i, y + j, pixel);
                        }
                    }
                }
            }

            return result;
        }
    }
}
