using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using UnityEngine;

namespace ToolDrawMapKPAH
{
    public partial class EditImage : Form
    {
        public class ImageWithId
        {
            public int Id { get; set; }
            public Image Image { get; set; }
        }
        ImageWithId[] smallImagesWithIds;
        public EditImage()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private ImageWithId[] CutImageIntoSmaller(Image originalImage, int width, int height, int numColumns, int numRows)
        {
            int totalImages = numColumns * numRows;
            ImageWithId[] smallImagesWithIds = new ImageWithId[totalImages];

            int index = 0;
            for (int y = 0; y < numRows; y++)
            {
                for (int x = 0; x < numColumns; x++)
                {
                    Rectangle rect = new Rectangle(x * width, y * height, width, height);
                    Bitmap smallBitmap = new Bitmap(rect.Width, rect.Height);
                    using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(smallBitmap))
                    {
                        g.DrawImage(originalImage, 0, 0, rect, GraphicsUnit.Pixel);
                    }

                    ImageWithId imageWithId = new ImageWithId
                    {
                        Id = index + 1,
                        Image = smallBitmap
                    };

                    smallImagesWithIds[index++] = imageWithId;
                }
            }

            return smallImagesWithIds;
        }

        private Image CreateImageFromBytes(byte[] imageData)
        {
            Image image = null;
            try
            {
                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    image = Image.FromStream(ms);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            return image;
        }

        private void label3_Click(object sender, EventArgs e)
        {
            ResizeForm resizeform = new ResizeForm();
            resizeform.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog2 = new OpenFileDialog();

            openFileDialog2.Title = "Select the bytes you want to convert to Image";
            openFileDialog2.Filter = "Image Files|*.bytes;*.byte";
            openFileDialog2.FilterIndex = 1;
            openFileDialog2.RestoreDirectory = true;

            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filename = openFileDialog2.FileName;
                    byte[] imageData = File.ReadAllBytes(filename);
                    Image originalImage = CreateImageFromBytes(imageData);

                    if (originalImage != null)
                    {
                        string newFilePath = Path.Combine(@"ByteToImage", Path.GetFileNameWithoutExtension(filename) + ".png");

                        originalImage.Save(newFilePath, ImageFormat.Png);
                        MessageBox.Show("Image saved successfully at: " + newFilePath);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: Could not read file from disk or save bytes. Original error: " + ex.Message);
                }
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog2 = new OpenFileDialog();

            openFileDialog2.Title = "Select the image you want to convert to bytes";
            openFileDialog2.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
            openFileDialog2.FilterIndex = 1;
            openFileDialog2.RestoreDirectory = true;

            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filename = openFileDialog2.FileName;

                    byte[] imageData = File.ReadAllBytes(filename);

                    string outputFilename = Path.ChangeExtension(@"ImageToByte", ".bytes");
                    File.WriteAllBytes(outputFilename, imageData);

                    MessageBox.Show("File saved as " + outputFilename);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: Could not read file from disk or save bytes. Original error: " + ex.Message);
                }
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            cropimage crop = new cropimage();
            crop.Show();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            //rename
            RenameForm renameform = new RenameForm();
            renameform.Show();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            reductPixel reductPixel = new reductPixel();
            reductPixel.Show();
        }



        private void label9_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = true;
            openFileDialog.Filter = "Image Files (*.jpg, *.jpeg, *.png)|*.jpg; *.jpeg; *.png";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                List<Image> images = new List<Image>();

                foreach (string fileName in openFileDialog.FileNames)
                {
                    Image img = Image.FromFile(fileName);
                    images.Add(img);
                }

                // Sắp xếp các hình ảnh theo thứ tự từ trên xuống dưới (nếu cần)
                images.Sort((img1, img2) => img1.Height.CompareTo(img2.Height));

                // Gộp các hình ảnh thành một ảnh duy nhất
                int maxWidth = images.Max(img => img.Width);
                int totalHeight = images.Sum(img => img.Height);
                Bitmap combinedImage = new Bitmap(maxWidth, totalHeight);

                using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(combinedImage))
                {
                    int y = 0;
                    foreach (Image img in images)
                    {
                        g.DrawImage(img, 0, y);
                        y += img.Height + 1;
                    }
                }

                // Lưu ảnh kết quả vào tệp tin
                string savePath = Path.Combine(@"CombineImage", "combineImage.png"); // Đổi phần mở rộng tệp theo định dạng bạn muốn lưu
                combinedImage.Save(savePath, ImageFormat.Png);

                // Thông báo hoặc hiển thị ảnh kết quả tại đây (tuỳ vào yêu cầu của bạn)
                MessageBox.Show("Combined image saved successfully.");
            }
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

        private void label1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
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
    }
}
