using AForge.Imaging;
using AForge.Imaging.Filters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UnityEngine;
using static ToolDrawMapKPAH.Form1;
using static ToolDrawMapKPAH.test;
using Graphics = System.Drawing.Graphics;

namespace ToolDrawMapKPAH
{
    public partial class test : Form
    {
        public test()
        {
            InitializeComponent();
        }

        public class ImageWithId
        {
            public int Id { get; set; }
            public System.Drawing.Image Image { get; set; }
        }

        public Tilemap tilemap;

        public class TreeWithId
        {
            public int Id { get; set; }
            public System.Drawing.Image Image { get; set; }
            public Size size { get; set; }
        }
        ImageWithId[] smallImagesWithIds;
        TreeWithId[] TreeImageId;
        private void button1_Click(object sender, EventArgs e)
        {
            LoadImagesAndDisplay();
            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            openFileDialog1.Title = "Select an Image File";
            openFileDialog1.Filter = "All files (*.*)|*.*";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filename = openFileDialog1.FileName;

                    byte[] imageData = File.ReadAllBytes(filename);
                    System.Drawing.Image originalImage = CreateImageFromBytes(imageData);

                    if (originalImage != null)
                    {
                        panel2.Controls.Clear();

                        int smallImageWidth = 16;
                        int smallImageHeight = 16;
                        int spacing = 4;
                        int numColumns = originalImage.Width / smallImageWidth;
                        int numRows = originalImage.Height / smallImageHeight;
                        int totalImages = numColumns * numRows;

                        smallImagesWithIds = CutImageIntoSmaller(originalImage, smallImageWidth, smallImageHeight, numColumns, numRows);

                        int x = 0;
                        int y = 0;

                        foreach (var imageWithId in smallImagesWithIds)
                        {
                            PictureBox pictureBox = new PictureBox();
                            pictureBox.Image = imageWithId.Image;
                            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                            pictureBox.Size = new Size(smallImageWidth, smallImageHeight);
                            pictureBox.Location = new Point(x, y);
                            panel2.Controls.Add(pictureBox);
                            pictureBox.Tag = imageWithId;
                            pictureBox.Click += PictureBox_Click;

                            x += smallImageWidth + spacing;

                            if (x + smallImageWidth > panel2.Width)
                            {
                                x = 0;
                                y += smallImageHeight + spacing;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: Could not read file from disk. Original error: " + ex.Message);
                }
            }

        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox pictureBox = sender as PictureBox;
            if (pictureBox != null && pictureBox.Tag is ImageWithId)
            {
                ImageWithId imageWithId = pictureBox.Tag as ImageWithId;
                MessageBox.Show($"ID of the image: {imageWithId.Id}");
            }
        }
        //pictureBox2.BackColor = Color.Transparent;
        //pictureBox2.Dock = DockStyle.Fill;
        private System.Drawing.Image CreateImageFromBytes(byte[] imageData)
        {
            System.Drawing.Image image = null;
            try
            {
                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    image = System.Drawing.Image.FromStream(ms);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            return image;
        }

        private ImageWithId[] CutImageIntoSmaller(System.Drawing.Image originalImage, int width, int height, int numColumns, int numRows)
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
                    using (Graphics g = Graphics.FromImage(smallBitmap))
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


        public static Images[][] img = new Images[3][];

        private static int typeTile;

        public static int[] typeOfTile;

        public static Images imgtileSmall;

        public static sbyte mauTile;
        // đọc và tự xác định phạm vi hình ảnh
        private void button2_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            OpenFileDialog openFileDialog2 = new OpenFileDialog();

            openFileDialog2.Title = "Select the image you want to process";
            openFileDialog2.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
            openFileDialog2.FilterIndex = 1;
            openFileDialog2.RestoreDirectory = true;

            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filename = openFileDialog2.FileName;
                    Bitmap originalBitmap = (Bitmap)System.Drawing.Image.FromFile(filename);

                    PictureBox originalPictureBox = new PictureBox
                    {
                        Image = originalBitmap,
                        SizeMode = PictureBoxSizeMode.AutoSize,
                        Location = new Point(0, 0)
                    };
                    panel1.Controls.Add(originalPictureBox);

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

                    Bitmap resultBitmap = new Bitmap(originalBitmap.Width, originalBitmap.Height);
                    using (Graphics g = Graphics.FromImage(resultBitmap))
                    {
                        g.DrawImage(originalBitmap, 0, 0);
                        
                        foreach (Blob blob in blobs)
                        {
                            Rectangle rect = blob.Rectangle;
                            rect.Width = rect.Width + 2;
                            rect.Height = rect.Height + 2;
                            using (Pen pen = new Pen(System.Drawing.Color.Red, 1))
                                {
                                    g.DrawRectangle(pen, rect);
                                }
                            
                        }
                    }

                    PictureBox resultPictureBox = new PictureBox
                    {
                        Image = resultBitmap,
                        SizeMode = PictureBoxSizeMode.AutoSize,
                        Location = new Point(originalBitmap.Width - 1, -1)
                    };
                    panel1.Controls.Add(resultPictureBox);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private bool IsLikelyLegOrFoot(Blob blob, Bitmap binaryImage)
        {
            double aspectRatio = (double)blob.Rectangle.Width / blob.Rectangle.Height;
            return (aspectRatio > 0.5 && aspectRatio < 1.5 && blob.Rectangle.Height > blob.Rectangle.Width);
        }

        private bool IsLikelyHead(Blob blob, Bitmap binaryImage)
        {
            double aspectRatio = (double)blob.Rectangle.Width / blob.Rectangle.Height;
            return (aspectRatio > 0.8 && aspectRatio < 1.2 && blob.Area > 100);
        }

        private bool IsLikelyBird(Blob blob, Bitmap binaryImage)
        {
            double aspectRatio = (double)blob.Rectangle.Width / blob.Rectangle.Height;
            return (aspectRatio > 1.2 && aspectRatio < 2.0 && blob.Area > 50);
        }

        private void test_Load(object sender, EventArgs e)
        {
            try
            {
                string filename = "res/pngtile/t.bytes";

                byte[] imageData = File.ReadAllBytes(filename);
                System.Drawing.Image originalImage = CreateImageFromBytes(imageData);

                if (originalImage != null)
                {
                    panel2.Controls.Clear();

                    int smallImageWidth = 16;
                    int smallImageHeight = 16;
                    int spacing = 4;
                    int numColumns = originalImage.Width / smallImageWidth;
                    int numRows = originalImage.Height / smallImageHeight;
                    int totalImages = numColumns * numRows;

                    smallImagesWithIds = CutImageIntoSmaller(originalImage, smallImageWidth, smallImageHeight, numColumns, numRows);

                    int x = 0;
                    int y = 0;

                    foreach (var imageWithId in smallImagesWithIds)
                    {
                        PictureBox pictureBox = new PictureBox();
                        pictureBox.Image = imageWithId.Image;
                        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                        pictureBox.Size = new Size(smallImageWidth, smallImageHeight);
                        pictureBox.Location = new Point(x, y);
                        panel2.Controls.Add(pictureBox);
                        pictureBox.Tag = imageWithId;
                        pictureBox.Click += PictureBox_Click;

                        x += smallImageWidth + spacing;

                        if (x + smallImageWidth > panel2.Width)
                        {
                            x = 0;
                            y += smallImageHeight + spacing;
                        }
                    }

                    panel2.AutoScroll = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: Could not read file from disk. Original error: " + ex.Message);
            }
            LoadImagesAndDisplay();
        }

        private void LoadImagesAndDisplay()
        {
            string[] imageFiles = Directory.GetFiles("res/tree", "*.png");

            // Sort the files by their numeric filenames
            Array.Sort(imageFiles, (x, y) =>
            {
                int numX = int.Parse(Path.GetFileNameWithoutExtension(x));
                int numY = int.Parse(Path.GetFileNameWithoutExtension(y));
                return numX.CompareTo(numY);
            });

            TreeImageId = new TreeWithId[imageFiles.Length];

            for (int i = 0; i < imageFiles.Length; i++)
            {
                string imagePath = imageFiles[i];
                System.Drawing.Image image = System.Drawing.Image.FromFile(imagePath);

                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(imagePath);

                int.TryParse(fileNameWithoutExtension, out int ids);

                TreeWithId tree = new TreeWithId
                {
                    Id = ids,
                    Image = image,
                    size = image.Size
                };

                TreeImageId[i] = tree;

                PictureBox pictureBox = new PictureBox
                {
                    Image = image,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Location = new Point(i * 110 + 10, 10),
                    Size = new Size(image.Size.Width, image.Size.Height)
                };
                if (i != 20 && i != 29)
                {
                    panel3.Controls.Add(pictureBox);
                }
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            int.TryParse(textBox1.Text, out typeTile);
            richTextBox1.Text = "";
            loadMapx(typeTile, ReadAllSBytes("res/map/" + typeTile + ".bytes"));
        }

        public static sbyte[] ReadAllSBytes(string filePath)
        {
            byte[] byteArray = File.ReadAllBytes(filePath);

            sbyte[] sbyteArray = new sbyte[byteArray.Length];
            for (int i = 0; i < byteArray.Length; i++)
            {
                sbyteArray[i] = unchecked((sbyte)byteArray[i]);
            }

            return sbyteArray;
        }
        // done đọc
        public void loadMapx(int level, sbyte[] byteMap)
        {
            try
            {
                loadTileImage(level);
                
                DataInputStream dataInputStream;
                string filePath = "res/map/" + level + ".bytes";
                if (byteMap == null)
                {
                    dataInputStream = DataInputStream.getResourceAsStream(filePath);
                }
                else
                {
                    dataInputStream = new DataInputStream(byteMap);
                }


                int mapWidth = dataInputStream.read();
                int mapHeight = dataInputStream.read();
                richTextBox1.AppendText("Map Width: " + mapWidth + Environment.NewLine);
                richTextBox1.AppendText("Map Height: " + mapHeight + Environment.NewLine);
                /*//tạo ra kích thước của map
                Panel paneltest = new Panel();
                paneltest.Size = new Size(mapWidth * 16, mapHeight * 16);
                paneltest.BackColor = System.Drawing.Color.Gray;
                paneltest.Paint += new PaintEventHandler(paneltest_Paint);
                void paneltest_Paint(object sender, PaintEventArgs e)
                {
                    Graphics g = e.Graphics;
                    Pen pen = new Pen(System.Drawing.Color.Black);

                    for (int x = 0; x <= paneltest.Width; x += 16)
                    {
                        g.DrawLine(pen, new Point(x, 0), new Point(x, paneltest.Height));
                    }

                    for (int y = 0; y <= paneltest.Height; y += 16)
                    {
                        g.DrawLine(pen, new Point(0, y), new Point(paneltest.Width, y));
                    }
                }
                panel1.Controls.Add(paneltest);*/

                Tilemap.pxw = mapWidth << 4;
                Tilemap.pxh = mapHeight << 4;
                Tilemap.map = new short[mapWidth * mapHeight];
                Tilemap.tileTop.clear();
                Tilemap.type = new int[mapWidth * mapHeight];

                for (int j = 0; j < mapWidth * mapHeight; j++)
                {
                    Tilemap.map[j] = (short)dataInputStream.read();
                    richTextBox2.Text += "map" + j + ": " + Tilemap.map[j] + "\n";
                    if (Tilemap.typeOfTile == null)
                    {
                        // Example initialization, replace with your actual initialization logic
                        Tilemap.typeOfTile = new int[(int)Tilemap.map.Length];
                    }
                    if (Tilemap.map[j] == 254)
                    {
                        Tilemap.map[j] = 255;
                    }
                    if (Tilemap.map[j] != 255 && Tilemap.map[j] != -1)
                    {
                        if (Tilemap.typeOfTile != null && Tilemap.map[j] >= 0 && Tilemap.map[j] < Tilemap.typeOfTile.Length)
                        {
                            Tilemap.type[j] = Tilemap.typeOfTile[(int)Tilemap.map[j]];
                        }
                        else
                        {
                            Tilemap.type[j] = -1; // Default value if typeOfTile lookup fails
                        }
                    }
                    if (Tilemap.map[j] >= 0 && Tilemap.map[j] < smallImagesWithIds.Length && smallImagesWithIds[Tilemap.map[j]] != null)
                    {
                        int row = j / mapWidth;
                        int col = j % mapWidth;

                        /*// Vẽ hình ảnh từ smallImagesWithIds lên paneltest
                        using (Graphics g = paneltest.CreateGraphics())
                        {
                            g.DrawImage(smallImagesWithIds[Tilemap.map[j]].Image, col * 16, row * 16, 16, 16);
                        }*/
                    }
                    //richTextBox2.Text += "type" + j + ": " + Tilemap.type[j] + "\n";
                }

                for (; ; )
                {
                    int x = dataInputStream.read();
                    if (x == 255) break;
                    int y = dataInputStream.read();
                    int width = dataInputStream.read();
                    int height = dataInputStream.read();
                    for (int i = y; i < y + height; i++)
                    {
                        for (int j = x; j < x + width; j++)
                        {
                            short index = (short)dataInputStream.read();
                            if (index != 255)
                            {
                                richTextBox1.AppendText($"Tile Top at ({x},{y}) (w: {width}, h: {height}): {index}" + Environment.NewLine);
                                    if (index >= 0 && index < smallImagesWithIds.Length && smallImagesWithIds[index] != null)
                                    {
                                    /*// Vẽ hình ảnh từ tileImages lên panel1
                                    using (Graphics g = paneltest.CreateGraphics())
                                    {
                                        g.DrawImage(smallImagesWithIds[index].Image, j * 16, i * 16, 16, 16);
                                    }*/
                                }
                                
                            }
                        }
                    }
                }

                for (; ; )
                {
                    int x = dataInputStream.read();
                    if (x == 255) break;
                    int y = dataInputStream.read();
                    short index = (short)dataInputStream.read();
                    if (index != 255)
                    {
                        richTextBox1.AppendText($"Additional Tile Top at ({x},{y}): {index}" + Environment.NewLine);
                        if (index >= 0 && index < smallImagesWithIds.Length && smallImagesWithIds[index] != null)
                        {
                            /*// Vẽ hình ảnh từ tileImages lên panel1
                            using (Graphics g = paneltest.CreateGraphics())
                            {
                                g.DrawImage(smallImagesWithIds[index].Image, x * 16, y * 16, 16, 16);
                            }*/
                        }
                    }
                }
                mVector mVector = new mVector();
                for (; ; )
                {
                    int type = dataInputStream.read();
                    if (type == 254) type = 255;
                    if (type == 255) break;
                    int y = dataInputStream.read();
                    int x = dataInputStream.read();

                    richTextBox1.AppendText($"Tree at ({y},{type}) Type: {x}" + Environment.NewLine);
                    if (x >= 0 && x < TreeImageId.Length && TreeImageId[x] != null)
                    {
                        /*// Vẽ hình ảnh từ TreeImageId lên panel1
                        using (Graphics g = paneltest.CreateGraphics())
                        {
                            //if (TreeImageId[x].size.Height)
                            if (x == 35)
                            {
                                g.DrawImage(TreeImageId[x].Image, type * 16 - 16, y * 16 - (TreeImageId[x].size.Height), TreeImageId[x].size.Width, TreeImageId[x].size.Height);
                            }  else if (x == 0)
                            {
                                g.DrawImage(TreeImageId[x].Image, type * 16 - 32, y * 16 - (TreeImageId[x].size.Height - 16), TreeImageId[x].size.Width, TreeImageId[x].size.Height);
                            }
                            else if (x == 2)
                            {
                                g.DrawImage(TreeImageId[x].Image, type * 16 - 20, y * 16 - (TreeImageId[x].size.Height - 16), TreeImageId[x].size.Width, TreeImageId[x].size.Height);
                            }
                            else if (x == 13)
                            {
                                g.DrawImage(TreeImageId[x].Image, type * 16, y * 16 - 14, TreeImageId[x].size.Width, TreeImageId[x].size.Height);
                            }
                            else if (x == 21)
                            {
                                g.DrawImage(TreeImageId[x].Image, type * 16, y * 16 - 16, TreeImageId[x].size.Width, TreeImageId[x].size.Height);
                            }
                            else if (x == 14)
                            {
                                g.DrawImage(TreeImageId[x].Image, type * 16, y * 16 - 6, TreeImageId[x].size.Width, TreeImageId[x].size.Height);
                            }
                            else if (x == 36)
                            {
                                g.DrawImage(TreeImageId[x].Image, type * 16 - 4, y * 16 - 18, TreeImageId[x].size.Width, TreeImageId[x].size.Height);
                            }
                            else if (x == 17)
                            {
                                g.DrawImage(TreeImageId[x].Image, type * 16 - 4, y * 16 - 6, TreeImageId[x].size.Width, TreeImageId[x].size.Height);
                            }
                            else if (x == 11)
                            {
                                g.DrawImage(TreeImageId[x].Image, type * 16 + 6, y * 16 - (TreeImageId[x].size.Height - 24), TreeImageId[x].size.Width, TreeImageId[x].size.Height);
                            }
                            else
                            {
                                g.DrawImage(TreeImageId[x].Image, type * 16, y * 16, TreeImageId[x].size.Width, TreeImageId[x].size.Height);
                            }
                        }*/
                    }
                }
                Tilemap.isOfflineMap = (dataInputStream.read() == 1);
                int numPoints = dataInputStream.read();
                for (int i = 0; i < numPoints; i++)
                {
                    int x = dataInputStream.read();
                    int y = dataInputStream.read();
                    int[] array = new int[]{
                    dataInputStream.read(),
                    dataInputStream.read()
                };
                    short value = 0;
                    for (int j = 1; j >= 0; j--)
                    {
                        value = (short)(value << 8);
                        value |= (short)(255 & array[j]);
                    }
                    int toX = dataInputStream.read();
                    int toY = dataInputStream.read();
                    richTextBox1.AppendText($"Point Pop at ({x},{y}): To ({toX},{toY}) Value: {value}" + Environment.NewLine);
                }

                int numNPCs = dataInputStream.read();
                for (int i = 0; i < numNPCs; i++)
                {
                    int npcType = dataInputStream.read();
                    int npcX = dataInputStream.read();
                    int npcY = dataInputStream.read();
                    richTextBox1.AppendText($"NPC {i + 1}: Type {npcType}, Position ({npcX},{npcY})" + Environment.NewLine);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading map: " + ex.Message);
            }
        }

        
        public static Images __createImage(int w, int h)
        {
            Images image = new Images();
            image.texture = new Texture2D(w, h);
            image.w = w;
            image.h = h;
            Images.setTextureQuality(image);
            return image;
        }

        public void loadTileImage(int lv)
        {
            typeTile = 0;
            try
            {
                DataInputStream resourceAsStream;
                if (lv > 200)
                {
                    typeTile = 0;
                    resourceAsStream = DataInputStream.getResourceAsStream("res/t_thanh");
                    mauTile = 0;
                    imgtileSmall = __createImages("res/pngtile/t_thanh_s");
                }
                else if (lv < 110)
                {
                    typeTile = 1;
                    resourceAsStream = DataInputStream.getResourceAsStream("res/t");
                    imgtileSmall = __createImages("res/pngtile/t_small");
                    mauTile = 1;
                }
                else
                {
                    typeTile = 2;
                    resourceAsStream = DataInputStream.getResourceAsStream("res/t_hang");
                    imgtileSmall = __createImages("res/pngtile/t_hang_s");
                    mauTile = 2;
                }
                try
                {
                    typeOfTile = null;
                    typeOfTile = new int[resourceAsStream.available()];
                    for (int i = 0; i < typeOfTile.Length; i++)
                    {
                        typeOfTile[i] = resourceAsStream.readUnsignedByte();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error Load Back Tile");
                }
            }
            catch (Exception ex2)
            {
                Console.WriteLine(ex2.StackTrace + "  load tile loi");
            }
        }

        private Images __createImages(string filename)
        {
            Images Images = new Images();
            TextAsset textAsset = (TextAsset)Resources.Load(filename, typeof(TextAsset));
            if (textAsset == null || textAsset.bytes == null || textAsset.bytes.Length == 0)
            {
                Debug.LogError("Create Images " + filename + " fail");
                return null;
            }
            Images.texture.LoadImage(textAsset.bytes);
            Images.w = Images.texture.width;
            Images.h = Images.texture.height;
            Images.setTextureQuality(Images);

            return Images;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog2 = new OpenFileDialog();

            openFileDialog2.Title = "Select an Image File";
            openFileDialog2.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
            openFileDialog2.FilterIndex = 1;
            openFileDialog2.RestoreDirectory = true;

            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filename = openFileDialog2.FileName;

                    byte[] imageData = File.ReadAllBytes(filename);

                    string outputFilename = Path.ChangeExtension(filename, ".bytes");
                    File.WriteAllBytes(outputFilename, imageData);

                    MessageBox.Show("File saved as " + outputFilename);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: Could not read file from disk or save bytes. Original error: " + ex.Message);
                }
            }
        }

        
        private int[] fpos; private int[] flen; private sbyte[] fullData; public string[] fname; private int nFile;
        private void button6_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            openFileDialog1.Title = "Select an Image File";
            openFileDialog1.Filter = "All files (*.*)|*.*";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string filename = openFileDialog1.FileName;
                richTextBox2.Text += "Đã đọc file \n";
                try
                {
                    for (int i = 0; i < this.nFile; i++)
                    {
                        if (this.fname[i].CompareTo(filename) == 0)
                        {
                            sbyte[] array = new sbyte[this.flen[i]];
                            Array.Copy(this.fullData, this.fpos[i], array, 0, this.flen[i]);
                            richTextBox2.Text += "Done If \n";
                        }
                        richTextBox2.Text += "Not If \n";
                    }
                    richTextBox2.Text += "Done For \n";
                }
                catch (Exception)
                {
                    richTextBox2.Text += ("File '" + filename + "' not found!");
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            openFileDialog1.Title = "Select an Image File";
            openFileDialog1.Filter = "All files (*.*)|*.*";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string filename = openFileDialog1.FileName;
                string outputFilePath = "testread.txt";

                ReadByteFileAndSaveToText(filename, outputFilePath);
                LoadMapFromTextFile(outputFilePath);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string inputFilePath = "testread.txt";
            LoadMapFromTextFile(inputFilePath);
        }

        public void LoadMapFromTextFile(string inputFilePath)
        {
            try
            {
                string[] lines = File.ReadAllLines(inputFilePath);
                List<byte> byteList = new List<byte>();

                foreach (string line in lines)
                {
                    string[] byteStrings = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string byteString in byteStrings)
                    {
                        byteList.Add(Convert.ToByte(byteString, 16));
                    }
                }

                byte[] byteArray = byteList.ToArray();
                using (MemoryStream memoryStream = new MemoryStream(byteArray))
                using (BinaryReader binaryReader = new BinaryReader(memoryStream))
                {
                    int mapWidth = binaryReader.ReadByte();
                    int mapHeight = binaryReader.ReadByte();
                    richTextBox1.AppendText($"Map Width: {mapWidth}\n");
                    richTextBox1.AppendText($"Map Height: {mapHeight}\n");

                    for (int j = 0; j < mapWidth * mapHeight; j++)
                    {
                        int row = j / mapWidth;
                        int col = j % mapWidth;
                        int index = binaryReader.ReadByte();
                        richTextBox1.AppendText($"Tile [{j}] - Row: {row}, Col: {col}, Index: {index}\n");
                    }

                    while (true)
                    {
                        int x = binaryReader.ReadByte();
                        if (x == 255) break;
                        int y = binaryReader.ReadByte();
                        int width = binaryReader.ReadByte();
                        int height = binaryReader.ReadByte();
                        richTextBox1.AppendText($"Rectangle - X: {x}, Y: {y}, Width: {width}, Height: {height}\n");
                        for (int i = y; i < y + height; i++)
                        {
                            for (int j = x; j < x + width; j++)
                            {
                                short index = binaryReader.ReadByte();
                                if (index != 255)
                                {
                                    richTextBox1.AppendText($"Tile Top - X: {j}, Y: {i}, Index: {index}\n");
                                }
                            }
                        }
                    }

                    while (true)
                    {
                        int x = binaryReader.ReadByte();
                        if (x == 255) break;
                        int y = binaryReader.ReadByte();
                        short index = binaryReader.ReadByte();
                        if (index != 255)
                        {
                            richTextBox1.AppendText($"Tile Top Top - X: {x}, Y: {y}, Index: {index}\n");
                        }
                    }

                    while (true)
                    {
                        int x = binaryReader.ReadByte();
                        if (x == 255) break;
                        int y = binaryReader.ReadByte();
                        int type = binaryReader.ReadByte();
                        richTextBox1.AppendText($"Tree - Type: {type}, X: {x}, Y: {y}\n");
                    }

                    Tilemap.isOfflineMap = (binaryReader.ReadByte() == 1);
                    richTextBox1.AppendText($"Is Offline Map: {Tilemap.isOfflineMap}\n");

                    int numPoints = binaryReader.ReadByte();
                    richTextBox1.AppendText($"Number of Points: {numPoints}\n");
                    for (int i = 0; i < numPoints; i++)
                    {
                        int x = binaryReader.ReadByte();
                        int y = binaryReader.ReadByte();
                        int[] array = new int[]
                        {
                    binaryReader.ReadByte(),
                    binaryReader.ReadByte()
                        };
                        richTextBox1.AppendText($"Point [{i}] - X: {x}, Y: {y}, Array: [{array[0]}, {array[1]}]\n");
                    }

                    int numNPCs = binaryReader.ReadByte();
                    richTextBox1.AppendText($"Number of NPCs: {numNPCs}\n");
                    for (int i = 0; i < numNPCs; i++)
                    {
                        int npcType = binaryReader.ReadByte();
                        int npcX = binaryReader.ReadByte();
                        int npcY = binaryReader.ReadByte();
                        richTextBox1.AppendText($"NPC [{i}] - Type: {npcType}, X: {npcX}, Y: {npcY}\n");
                    }
                }
            }
            catch (Exception ex)
            {
                richTextBox1.AppendText($"Error loading map from text file: {ex.Message}\n");
            }
        }



        public static void ReadByteFileAndSaveToText(string inputFilePath, string outputFilePath)
        {
            try
            {
                // Đọc tất cả các byte từ file input
                byte[] byteData = File.ReadAllBytes(inputFilePath);

                // Tạo một StringBuilder để xây dựng nội dung output
                StringBuilder output = new StringBuilder();

                // Duyệt qua từng byte và thêm vào output
                for (int i = 0; i < byteData.Length; i++)
                {
                    output.AppendFormat("{0:X2} ", byteData[i]);

                    // Xuống dòng sau mỗi 16 byte để dễ đọc
                    if ((i + 1) % 16 == 0)
                    {
                        output.AppendLine();
                    }
                }

                // Ghi output vào file text
                File.WriteAllText(outputFilePath, output.ToString());

                Console.WriteLine($"Đã đọc file byte và lưu kết quả vào {outputFilePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Có lỗi xảy ra: {ex.Message}");
            }
        }


        
    }
}
