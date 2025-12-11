using AForge.Imaging.Filters;
using AForge.Imaging;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ToolDrawMapKPAH
{
    public partial class cropimage : Form
    {
        public cropimage()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void label4_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string fileName in openFileDialog.FileNames)
                {
                    System.Drawing.Image originalImage = System.Drawing.Image.FromFile(fileName);

                    int cropWidth = 0;
                    int cropHeight = int.Parse(textBox1.Text);
                    bool onlyWidth = false;

                    if (string.IsNullOrEmpty(textBox2.Text) || textBox2.Text == "0" || textBox2.Text == "1")
                    {
                        onlyWidth = true;
                    }
                    else
                    {
                        cropWidth = int.Parse(textBox2.Text);
                    }

                    string outputDirectory = @"ImageCrop";
                    if (!Directory.Exists(outputDirectory))
                    {
                        Directory.CreateDirectory(outputDirectory);
                    }

                    if (onlyWidth)
                    {
                        int numCols = cropHeight;
                        int sectionHeight = originalImage.Height / numCols;

                        for (int x = 0; x < numCols; x++)
                        {
                            Bitmap croppedImage = new Bitmap(originalImage.Width, sectionHeight);
                            using (Graphics g = Graphics.FromImage(croppedImage))
                            {
                                g.DrawImage(
                                    originalImage,
                                    new Rectangle(0, 0, originalImage.Width, sectionHeight),
                                    new Rectangle(0, x * sectionHeight, originalImage.Width, sectionHeight),
                                    GraphicsUnit.Pixel);
                            }

                            string outputPath = Path.Combine(outputDirectory, $"cropped_image_{x}.jpg");
                            croppedImage.Save(outputPath);
                            croppedImage.Dispose();
                        }
                    }
                    else
                    {
                        int numCols = cropWidth;
                        int numRows = cropHeight;
                        int sectionWidth = originalImage.Height / numCols;
                        int sectionHeight = originalImage.Width / numRows;

                        for (int y = 0; y < numRows; y++)
                        {
                            for (int x = 0; x < numCols; x++)
                            {
                                Bitmap croppedImage = new Bitmap(originalImage.Width, sectionHeight);
                                using (Graphics g = Graphics.FromImage(croppedImage))
                                {
                                    g.DrawImage(
                                        originalImage,
                                        new Rectangle(0, 0, sectionWidth, sectionHeight),
                                        new Rectangle(x * sectionWidth, y * sectionHeight, sectionWidth, sectionHeight),
                                        GraphicsUnit.Pixel);
                                }

                                string outputPath = Path.Combine(outputDirectory, $"cropped_image_{x}_{y}.jpg");
                                croppedImage.Save(outputPath);
                                croppedImage.Dispose();
                            }
                        }
                    }

                    originalImage.Dispose();
                }

                MessageBox.Show("Ảnh đã được cắt và lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void label3_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog2 = new OpenFileDialog
            {
                Title = "Select the image you want to process",
                Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif",
                FilterIndex = 1,
                RestoreDirectory = true
            };

            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filename = openFileDialog2.FileName;
                    Bitmap originalBitmap = (Bitmap)System.Drawing.Image.FromFile(filename);

                    Bitmap processingBitmap = new Bitmap(originalBitmap);

                    Grayscale grayscaleFilter = new Grayscale(0.2125, 0.7154, 0.0721);
                    Bitmap grayImage = grayscaleFilter.Apply(processingBitmap);

                    Threshold thresholdFilter = new Threshold(8);
                    thresholdFilter.ApplyInPlace(grayImage);

                    Opening openingFilter = new Opening();
                    Bitmap cleanedImage = openingFilter.Apply(grayImage);

                    BlobCounter blobCounter = new BlobCounter
                    {
                        FilterBlobs = true,
                    };

                    blobCounter.ProcessImage(cleanedImage);
                    Blob[] blobs = blobCounter.GetObjectsInformation();

                    string fastCropImagePath = Path.Combine(Application.StartupPath, "fastCropImage");
                    if (!Directory.Exists(fastCropImagePath))
                    {
                        Directory.CreateDirectory(fastCropImagePath);
                    }

                    foreach (Blob blob in blobs)
                    {
                        Rectangle rect = blob.Rectangle;

                        using (Bitmap croppedImage = originalBitmap.Clone(rect, originalBitmap.PixelFormat))
                        {
                            string croppedFileName = Path.Combine(fastCropImagePath, $"cropped_{Guid.NewGuid()}.png");
                            croppedImage.Save(croppedFileName);
                        }
                    }

                    MessageBox.Show("Images cropped and saved successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void label4_MouseMove(object sender, MouseEventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                label.BackColor = Color.Black;
                label.ForeColor = Color.White;
            }
        }

        private void label4_MouseLeave(object sender, EventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                label.ForeColor = Color.Black;
                label.BackColor = Color.White;
            }
        }

        private void label5_MouseMove(object sender, MouseEventArgs e)
        {
            label5.ForeColor = Color.White;
            label5.BackColor = Color.Red;
        }

        private void label5_MouseLeave(object sender, EventArgs e)
        {
            label5.ForeColor = Color.Black;
            label5.BackColor = Color.White;
        }

        private void label6_MouseMove(object sender, MouseEventArgs e)
        {
            label6.BackColor = Color.LightSkyBlue;
            label6.ForeColor = Color.White;
        }

        private void label6_MouseLeave(object sender, EventArgs e)
        {
            label6.ForeColor = Color.Black;
            label6.BackColor = Color.White;
        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}
