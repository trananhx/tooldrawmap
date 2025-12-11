using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToolDrawMapKPAH.Class;
using ToolDrawMapKPAH.Usercontrols;

namespace ToolDrawMapKPAH
{
    public partial class Form1 : Form
    {
        private bool isMouseDown = false;
        private Point lastLocation;
        private bool showline = false;

        public Form1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private int Id = 0;

        
        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Text = "tile";
            IdTile.Text = Id.ToString();
            ArtLine();
            startTime();
            loadButtonMenu();
            CountTileSet();
            CountTree();
            LoadImagesAndDisplay();
            loadImgTile();
        }

        private void LoadImagesAndDisplay()
        {
            // Lấy tất cả các file hình ảnh có định dạng .png trong thư mục "res/tree"
            string[] imageFiles = Directory.GetFiles("res/tree", "*.png");

            // Sắp xếp các file hình ảnh theo số ID (phần tên file trước đuôi mở rộng)
            Array.Sort(imageFiles, (x, y) =>
            {
                int numX = int.Parse(Path.GetFileNameWithoutExtension(x));
                int numY = int.Parse(Path.GetFileNameWithoutExtension(y));
                return numX.CompareTo(numY);
            });

            // Khởi tạo mảng TreeImageId với kích thước bằng số lượng hình ảnh
            Datagame.TreeImageId = new Datagame.TreeWithId[imageFiles.Length];

            // Lặp qua từng hình ảnh đã sắp xếp để tạo và lưu trữ đối tượng TreeWithId
            for (int i = 0; i < imageFiles.Length; i++)
            {
                string imagePath = imageFiles[i];
                // Tạo đối tượng Image từ đường dẫn file
                Image image = Image.FromFile(imagePath);

                // Lấy tên file không có đuôi mở rộng
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(imagePath);

                // Chuyển đổi tên file thành số nguyên (ID)
                int.TryParse(fileNameWithoutExtension, out int ids);

                // Tạo đối tượng TreeWithId và gán giá trị
                Datagame.TreeWithId tree = new Datagame.TreeWithId
                {
                    Id = ids,
                    Image = image,
                    size = image.Size
                };

                // Lưu đối tượng TreeWithId vào mảng TreeImageId
                Datagame.TreeImageId[i] = tree;
            }

            // Lặp qua từng đối tượng TreeWithId để tạo và hiển thị PictureBox
            foreach (var imageWithId in Datagame.TreeImageId)
            {
                PictureBox pictureBox = new PictureBox();
                pictureBox.Name = "Tree" + imageWithId.Id; // Đặt tên cho PictureBox
                pictureBox.Size = new Size(imageWithId.size.Width, imageWithId.size.Height); // Đặt kích thước cho PictureBox
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom; // Đặt chế độ hiển thị hình ảnh
                pictureBox.Image = imageWithId.Image; // Gán hình ảnh cho PictureBox
                pictureBox.Location = new Point(10, imageWithId.Id * 110 + 10); // Đặt vị trí cho PictureBox
                pictureBox.BorderStyle = BorderStyle.None; // Không hiển thị viền
                pictureBox.MouseDown += tree_MouseDown; // Đăng ký sự kiện MouseDown
                                                        // pictureBox.Click += PictureBox_Click; // Đăng ký sự kiện Click (đã bị comment)
                pictureBox.Tag = imageWithId; // Lưu đối tượng TreeWithId vào thuộc tính Tag
                                              // Nếu ID không phải 20 và 29, thêm PictureBox vào điều khiển ShowTree
                if (imageWithId.Id != 20 && imageWithId.Id != 29)
                {
                    ShowTree.Controls.Add(pictureBox);
                }
            }
        }


        private int fileCount;

        private void CountTileSet()
        {
            string folderPath = Path.Combine(Application.StartupPath, "res/pngtile");

            if (Directory.Exists(folderPath))
            {
                string[] byteFiles = Directory.GetFiles(folderPath, "*.bytes");

                fileCount = byteFiles.Length - 1;
            }
            else
            {
                MessageBox.Show("Thư mục pngtile không tồn tại.");
            }
        }

        private int treeCount;

        private void CountTree()
        {
            string folderPath = Path.Combine(Application.StartupPath, "res/Tree/InputStream");

            if (Directory.Exists(folderPath))
            {
                string[] byteFiles = Directory.GetFiles(folderPath, "*.bytes");

                treeCount = byteFiles.Length - 1;
            }
            else
            {
                MessageBox.Show("Thư mục InputStream không tồn tại.");
            }
        }


        private void loadButtonMenu()
        {
            inport.AddButton(global::ToolDrawMapKPAH.Properties.Resources.file_download);
            export.AddButton(global::ToolDrawMapKPAH.Properties.Resources.upload);
            clean.AddButton(global::ToolDrawMapKPAH.Properties.Resources.clean);
            contact.AddButton(global::ToolDrawMapKPAH.Properties.Resources.contact_us);
            buttonTool1.AddButton(global::ToolDrawMapKPAH.Properties.Resources.chevron_pointing_to_the_left);
            buttonTool2.AddButton(global::ToolDrawMapKPAH.Properties.Resources.right_arrow);
            DrawMobbt.AddButton(global::ToolDrawMapKPAH.Properties.Resources.scary_monster);
            EditImage.AddButton(global::ToolDrawMapKPAH.Properties.Resources.image_editing);

        }
        string filename = "res/pngtile/t.bytes";

        private void loadImgTile()
        {
            ShowImage.Controls.Clear();
            try
            {
                byte[] imageData = File.ReadAllBytes(filename);
                Image originalImage = CreateImageFromBytes(imageData);

                if (originalImage != null)
                {
                    ShowImage.Controls.Clear();

                    int smallImageWidth = 16;
                    int smallImageHeight = 16;
                    int spacing = 4;
                    int numColumns = originalImage.Width / (smallImageWidth);
                    int numRows = originalImage.Height / (smallImageHeight);
                    int totalImages = numColumns * numRows;

                    Datagame.smallImagesWithIds = Datagame.CutImageIntoSmaller(originalImage, (smallImageWidth), (smallImageHeight), numColumns, numRows);

                    int x = 0;
                    int y = 0;

                    foreach (var imageWithId in Datagame.smallImagesWithIds)
                    {
                        PictureBox pictureBox = new PictureBox();
                        pictureBox.Name = "Res" + imageWithId.Id;
                        pictureBox.Size = new Size(24, 24);
                        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                        pictureBox.Image = imageWithId.Image;
                        pictureBox.Location = new Point(x, y);
                        pictureBox.BorderStyle = BorderStyle.None;
                        pictureBox.MouseDown += c_MouseDown;
                        //pictureBox.Click += PictureBox_Click;
                        pictureBox.Tag = imageWithId;
                        ShowImage.Controls.Add(pictureBox);

                        x += smallImageWidth + spacing;

                        if (x + smallImageWidth > ShowImage.Width)
                        {
                            x = 0;
                            y += smallImageHeight + spacing;
                        }
                    }

                    ShowImage.AutoScroll = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: Could not read file from disk. Original error: " + ex.Message);
            }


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

        

        void c_MouseDown(object sender, MouseEventArgs e)
        {
            var pb = (PictureBox)sender;

            if (pb.Tag is Datagame.ImageWithId imageWithId)
            {
                if (comboBox1.SelectedItem != null)
                {
                    switch (comboBox1.Text)
                    {
                        case "tile":
                        case "tile top":
                        case "tile top top":
                            if (imageWithId.Image != null)
                            {
                                pb.DoDragDrop(imageWithId.Image, DragDropEffects.Copy);
                            }
                            break;
                        default:
                            MessageBox.Show("Vui lòng chọn một layer hợp lệ.");
                            break;
                    }
                }
                else
                {
                    MessageBox.Show("Đã chọn layer để vẽ đâu mà vẽ");
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin hình ảnh.");
            }
        }

        void tree_MouseDown(object sender, MouseEventArgs e)
        {
            var pb = (PictureBox)sender;

            if (pb.Tag is Datagame.TreeWithId imageWithId)
            {
                if (comboBox1.SelectedItem != null)
                {
                    switch (comboBox1.SelectedItem.ToString())
                    {
                        case "tree":
                            if (imageWithId.Image != null)
                            {
                                pb.DoDragDrop(imageWithId.Image, DragDropEffects.Copy);
                            }
                            break;
                        default:
                            MessageBox.Show("Vui lòng chọn một layer hợp lệ.");
                            break;
                    }
                }
                else
                {
                    MessageBox.Show("Đã chọn layer để vẽ đâu mà vẽ");
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin hình ảnh.");
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                showline = true;
                this.Refresh();
                Task.Invalidate();
            }
            else
            {
                showline = false;
                this.Refresh();
                Task.Invalidate();
            }
        }
        private Dictionary<Point, TreeItem> addedTreeItems = new Dictionary<Point, TreeItem>();
        public void startTime()
        {
            ListTree.Controls.Clear();
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 1;
            timer.Tick += (sender, e) =>
            {
                DataInputStream.update();

                foreach (Control control in Task.Controls)
                {
                    PictureBox pic = control as PictureBox;
                    if (pic != null)
                    {
                        LayerInfo layerInfo = (LayerInfo)pic.Tag;
                        if (layerInfo != null)
                        {
                            if (layerInfo.TileLayer == pictureBox1.Image)
                                layerInfo.TileLayer = null;
                            if (layerInfo.TileTopLayer == pictureBox1.Image)
                                layerInfo.TileTopLayer = null;
                            if (layerInfo.TileTop2Layer == pictureBox1.Image)
                                layerInfo.TileTop2Layer = null;
                            Point treeLocation = new Point(pic.Location.X / 24, pic.Location.Y / 24);

                            if (layerInfo.TreeLayer == pictureBox1.Image)
                            {
                                layerInfo.TreeLayer = null;

                                // Remove the corresponding TreeItem if it exists
                                if (addedTreeItems.TryGetValue(treeLocation, out TreeItem itemToRemove))
                                {
                                    ListTree.Controls.Remove(itemToRemove);
                                    addedTreeItems.Remove(treeLocation);

                                    // Adjust positions and ids of remaining TreeItems
                                    int newId = 0;
                                    foreach (var kvp in addedTreeItems.OrderBy(x => x.Value.Location.Y))
                                    {
                                        TreeItem item = kvp.Value;
                                        item.Location = new Point(0, 35 * newId);
                                        item.GetTreeItem(newId, item.Images, kvp.Key.X, kvp.Key.Y);
                                        newId++;
                                    }

                                    idTree = newId;
                                }
                            }
                            else if (layerInfo.TreeLayer != null)
                            {
                                if (!addedTreeItems.ContainsKey(treeLocation))
                                {
                                    TreeItem treeItem = new TreeItem();
                                    treeItem.Location = new Point(0, 35 * idTree);
                                    treeItem.GetTreeItem(idTree, layerInfo.TreeLayer, treeLocation.X, treeLocation.Y);
                                    ListTree.Controls.Add(treeItem);
                                    addedTreeItems.Add(treeLocation, treeItem);
                                    idTree++;
                                }
                            }
                            pic.Invalidate(); // Yêu cầu vẽ lại PictureBox
                        }
                    }
                }
                Task.Invalidate(); // Yêu cầu vẽ lại Task panel
            };
            timer.Start();
        }

        public void create(int w, int h)
        {
            Task.Controls.Clear();
            int name = 0;
            for (int i = 0; i < h; i++)
            {
                for (int j = 0; j < w; j++)
                {
                    name++;
                    PictureBox pic = new PictureBox()
                    {
                        Name = "pictureBox" + name,
                        Size = new Size(24, 24),
                        Location = new Point(j * 24, i * 24),
                        SizeMode = PictureBoxSizeMode.Zoom,
                    };
                    pic.SizeMode = PictureBoxSizeMode.Zoom;
                    pic.AllowDrop = true;
                    pic.BackColor = Color.Transparent;

                    pic.DragEnter += PictureBox_DragEnter;
                    pic.DragDrop += PictureBox_DragDrop;
                    pic.MouseMove += PictureBox_MouseMove;
                    pic.MouseDown += Picture_MouseDown;
                    pic.Paint += PictureBox_Paint;
                    pic.DragOver += PictureBox_DragOver;

                    // Tạo một Tag để lưu trữ thông tin về 4 layer
                    pic.Tag = new LayerInfo();

                    Task.Controls.Add(pic);
                    pic.BringToFront();
                }
            }
        }

        // Lớp để lưu trữ thông tin về 4 layer
        public class LayerInfo
        {
            public Image TileLayer { get; set; }
            public Image TileTopLayer { get; set; }
            public Image TileTop2Layer { get; set; }
            public Image TreeLayer { get; set; }
        }

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            PictureBox pic = (PictureBox)sender;
            LayerInfo layerInfo = (LayerInfo)pic.Tag;

            if (layerInfo.TileLayer != null && !checkBox5.Checked)
            {
                e.Graphics.DrawImage(layerInfo.TileLayer, 0, 0, pic.Width, pic.Height);
            }
            if (layerInfo.TileTopLayer != null && !checkBox2.Checked)
            {
                e.Graphics.DrawImage(layerInfo.TileTopLayer, 0, 0, pic.Width, pic.Height);
            }
            if (layerInfo.TileTop2Layer != null && !checkBox3.Checked)
            {
                e.Graphics.DrawImage(layerInfo.TileTop2Layer, 0, 0, pic.Width, pic.Height);
            }
            if (layerInfo.TreeLayer != null && !checkBox4.Checked)
            {
                e.Graphics.DrawImage(layerInfo.TreeLayer, 0, 0, pic.Width, pic.Height);
            }

            if (showline)
            {
                ControlPaint.DrawBorder(e.Graphics, pic.ClientRectangle, Color.Black, ButtonBorderStyle.Solid);
            }
        }



        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            var pb = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {

                if (pb.Image != null)
                {
                    pb.DoDragDrop(pb, DragDropEffects.Copy);
                }
            }
            var taskLocation = Task.PointToClient(pb.PointToScreen(e.Location));

            Task.Invalidate();
        }

        public void PictureBox_DragOver(object sender, DragEventArgs e)
        {
            if (Control.ModifierKeys == Keys.Shift)
            {
                PictureBox target = (PictureBox)sender;
                LayerInfo layerInfo = (LayerInfo)target.Tag;

                if (e.Data.GetDataPresent(DataFormats.Bitmap))
                {
                    Image source = (Bitmap)e.Data.GetData(DataFormats.Bitmap);

                    if (comboBox1.SelectedItem != null)
                    {
                        switch (comboBox1.SelectedItem.ToString())
                        {
                            case "tile":
                                layerInfo.TileLayer = source;
                                break;
                            case "tile top":
                                layerInfo.TileTopLayer = source;
                                break;
                            case "tile top top":
                                layerInfo.TileTop2Layer = source;
                                break;
                            case "tree":
                                
                                layerInfo.TreeLayer = source;
                                
                                break;
                            default:
                                MessageBox.Show("Vui lòng chọn một layer hợp lệ.");
                                return;
                        }

                        e.Effect = DragDropEffects.Copy;
                        target.Invalidate();

                    }
                    else
                    {
                        MessageBox.Show("Vui lòng chọn một layer để vẽ.");
                        e.Effect = DragDropEffects.None;
                    }
                }
                else
                {
                    e.Effect = DragDropEffects.None;
                }
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void PictureBox_DragEnter(object sender, DragEventArgs e)
        {
            if (comboBox1.SelectedItem != null && e.Data.GetDataPresent(DataFormats.Bitmap))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void PictureBox_DragDrop(object sender, DragEventArgs e)
        {
            PictureBox target = (PictureBox)sender;
            LayerInfo layerInfo = (LayerInfo)target.Tag;

            if (e.Data.GetDataPresent(DataFormats.Bitmap))
            {
                Image source = (Bitmap)e.Data.GetData(DataFormats.Bitmap);

                switch (comboBox1.SelectedItem.ToString())
                {
                    case "tile":
                        layerInfo.TileLayer = source;
                        break;
                    case "tile top":
                        layerInfo.TileTopLayer = source;
                        break;
                    case "tile top top":
                        layerInfo.TileTop2Layer = source;
                        break;
                    case "tree":
                        layerInfo.TreeLayer = source;
                        break;
                }

                target.Invalidate(); // Yêu cầu vẽ lại PictureBox
            }
        }

        public void Picture_MouseDown(object sender, MouseEventArgs e)
        {
            var pb = (PictureBox)sender;
            LayerInfo layerInfo = (LayerInfo)pb.Tag;

            if (comboBox1.SelectedItem != null)
            {
                Image imageToDrag = null;
                switch (comboBox1.SelectedItem.ToString())
                {
                    case "tile":
                        imageToDrag = layerInfo.TileLayer;
                        break;
                    case "tile top":
                        imageToDrag = layerInfo.TileTopLayer;
                        break;
                    case "tile top top":
                        imageToDrag = layerInfo.TileTop2Layer;
                        break;
                    case "tree":
                        imageToDrag = layerInfo.TreeLayer;
                        break;
                }
                if (imageToDrag != null)
                {
                    pb.DoDragDrop(imageToDrag, DragDropEffects.Copy);
                }
            }
            else
            {
                MessageBox.Show("Đã chọn layer để vẽ đâu mà vẽ");
            }
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn đóng cửa sổ không?", "", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void MinisizeButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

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



        private void txtW_TextChanged(object sender, EventArgs e)
        {
            ArtLine();
            Task.Controls.Remove(contactpanel);
        }

        private void txtH_TextChanged(object sender, EventArgs e)
        {
            ArtLine();
            Task.Controls.Remove(contactpanel);
        }

        private void ArtLine()
        {
            if (int.TryParse(txtW.Text, out _) && int.TryParse(txtH.Text, out _))
            {
                create(int.Parse(txtH.Text) / 24, int.Parse(txtW.Text) / 24);
            }
        }

        private void Task_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void buttonTool2_Click(object sender, EventArgs e)
        {
            if (Id < fileCount)
            {
                Id++;
                IdTile.Text = Id.ToString();
            }
            else if (Id == fileCount)
            {
                Id = 0;
                IdTile.Text = Id.ToString();
            }
            ChangeIdTile();
        }

        private void buttonTool1_Click(object sender, EventArgs e)
        {
            if (Id > 0)
            {
                Id--;
                IdTile.Text = Id.ToString();
            }
            else if (Id == 0)
            {
                Id = fileCount;
                IdTile.Text = Id.ToString();
            }
            ChangeIdTile();
        }

        private void ChangeIdTile()
        {
            string folderPath = Path.Combine(Application.StartupPath, "res/pngtile");

            if (Directory.Exists(folderPath))
            {
                string[] byteFiles = Directory.GetFiles(folderPath, "*.bytes");

                if (Id < byteFiles.Length)
                {
                    filename = byteFiles[Id];
                }
                else
                {
                    filename = "res/pngtile/t.bytes";
                }
            }
            else
            {
                filename = "res/pngtile/t.bytes";
            }
            loadImgTile();
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var pb = (PictureBox)sender;
                if (pb.Image != null)
                {
                    pb.DoDragDrop(pb.Image, DragDropEffects.Copy);
                }
            }
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            ((PictureBox)sender).DoDragDrop(((PictureBox)sender).Image, DragDropEffects.Copy);
        }

        private void Task_Move(object sender, EventArgs e)
        {
            ArtLine();
        }
        int idTree = 0;

        private void inport_Click(object sender, EventArgs e)
        {
            Task.Controls.Remove(contactpanel);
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

        TreeItem treeItem;

        public void LoadMapFromTextFile(string inputFilePath)
        {
            idTree = 0;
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

                    txtW.Text = (mapHeight * 24).ToString();
                    txtH.Text = (mapWidth * 24).ToString();

                    for (int j = 0; j < mapWidth * mapHeight; j++)
                    {
                        int row = j / mapWidth;
                        int col = j % mapWidth;
                        int index = binaryReader.ReadByte();
                        tile.Add(new data { id = j, index = (short)index, x = row, y = col });
                    }

                    while (true)
                    {
                        int x = binaryReader.ReadByte();
                        if (x == 255) break;
                        int y = binaryReader.ReadByte();
                        int width = binaryReader.ReadByte();
                        int height = binaryReader.ReadByte();

                        for (int i = y; i < y + height; i++)
                        {
                            for (int j = x; j < x + width; j++)
                            {
                                short index = binaryReader.ReadByte();
                                if (index != 255)
                                {
                                    tiletop.Add(new data { x = i, y = j, index = index });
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
                            tiletoptop.Add(new data { x = y, y = x, index = index });
                        }
                    }
                    
                    while (true)
                    {
                        int x = binaryReader.ReadByte();
                        if (x == 255) break;
                        int y = binaryReader.ReadByte();
                        int type = binaryReader.ReadByte();
                        tree.Add(new data { typeTree = (short)type, x = y, y = x });
                    }

                    Tilemap.isOfflineMap = (binaryReader.ReadByte() == 1);


                    int numPoints = binaryReader.ReadByte();

                    for (int i = 0; i < numPoints; i++)
                    {
                        int x = binaryReader.ReadByte();
                        int y = binaryReader.ReadByte();
                        int[] array = new int[]
                        {
                            binaryReader.ReadByte(),
                            binaryReader.ReadByte()
                        };

                    }

                    int numNPCs = binaryReader.ReadByte();

                    for (int i = 0; i < numNPCs; i++)
                    {
                        int npcType = binaryReader.ReadByte();
                        int npcX = binaryReader.ReadByte();
                        int npcY = binaryReader.ReadByte();
                        //npc.Add(new data { typeNpc = (short)npcType, x = npcX, y = npcY });
                    }
                    drawMap();
                    MessageBox.Show("Done");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading map from text file: {ex.Message}\n");
            }
        }

        public static void ReadByteFileAndSaveToText(string inputFilePath, string outputFilePath)
        {
            try
            {
                byte[] byteData = File.ReadAllBytes(inputFilePath);

                StringBuilder output = new StringBuilder();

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

        private void drawMap()
        {
            int mapWidth = int.Parse(txtH.Text) / 24;
            int mapHeight = int.Parse(txtW.Text) / 24;

            for (int y = 0; y < mapHeight; y++)
            {
                for (int x = 0; x < mapWidth; x++)
                {
                    PictureBox pb = (PictureBox)Task.Controls.Find($"pictureBox{y * mapWidth + x + 1}", false)[0];
                    LayerInfo layerInfo = (LayerInfo)pb.Tag;

                    if (tile.Any(t => t.x == y && t.y == x))
                    {
                        var tileData = tile.First(t => t.x == y && t.y == x);
                        layerInfo.TileLayer = Datagame.smallImagesWithIds[tileData.index].Image;
                    }

                    if (tiletop.Any(t => t.x == y && t.y == x))
                    {
                        var tiletopData = tiletop.First(t => t.x == y && t.y == x);
                        layerInfo.TileTopLayer = Datagame.smallImagesWithIds[tiletopData.index].Image;
                    }

                    if (tiletoptop.Any(t => t.x == y && t.y == x))
                    {
                        var tiletoptopData = tiletoptop.First(t => t.x == y && t.y == x);
                        layerInfo.TileTop2Layer = Datagame.smallImagesWithIds[tiletoptopData.index].Image;
                    }

                    if (tree.Any(t => t.x == y && t.y == x))
                    {
                        var treeData = tree.First(t => t.x == y && t.y == x);
                        layerInfo.TreeLayer = Datagame.TreeImageId[treeData.typeTree].Image;
                    }

                    pb.Invalidate();
                }
            }
        }


        private void Task_Paint(object sender, PaintEventArgs e)
        {
            foreach (Control control in Task.Controls)
            {
                if (control is PictureBox pb)
                {
                    LayerInfo layerInfo = (LayerInfo)pb.Tag;

                    if (layerInfo.TileLayer != null && !checkBox5.Checked)
                    {
                        e.Graphics.DrawImage(layerInfo.TileLayer, pb.Location.X, pb.Location.Y, pb.Width, pb.Height);
                    }

                    if (layerInfo.TileTopLayer != null && !checkBox2.Checked)
                    {
                        e.Graphics.DrawImage(layerInfo.TileTopLayer, pb.Location.X, pb.Location.Y, pb.Width, pb.Height);
                    }

                    if (layerInfo.TileTop2Layer != null && !checkBox3.Checked)
                    {
                        e.Graphics.DrawImage(layerInfo.TileTop2Layer, pb.Location.X, pb.Location.Y, pb.Width, pb.Height);
                    }

                    if (layerInfo.TreeLayer != null && !checkBox4.Checked)
                    {
                        e.Graphics.DrawImage(layerInfo.TreeLayer, pb.Location.X, pb.Location.Y, pb.Width, pb.Height);
                    }
                }
            }
        }

        private List<data> tile = new List<data>();

        private List<data> tiletop = new List<data>();

        private List<data> tiletoptop = new List<data>();

        private List<data> tree = new List<data>();

        private List<data> npc = new List<data>();

        public class data
        {
            public int id { get; set; }
            public int x { get; set; }
            public int y { get; set; }
            public short index { get; set; }
            public short typeTree { get; set; }
            public short typeNpc { get; set; }
            public int loai { get; set; }
        }

        private void export_Click(object sender, EventArgs e)
        {
            Task.Controls.Remove(contactpanel);
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Bytes File|*.bytes";
            saveFileDialog1.Title = "Save Map File";
            saveFileDialog1.ShowDialog();

            if (saveFileDialog1.FileName != "")
            {
                ExportMap(saveFileDialog1.FileName);
            }
        }

        private void ExportMap(string filePath)
        {
            try
            {
                byte endLine = 145;
                byte endLine2 = 110;
                byte sumEnd = (byte)(endLine + endLine2);
                DataOutputStream dos = new DataOutputStream();
                int mapWidth = int.Parse(txtH.Text) / 24;
                int mapHeight = int.Parse(txtW.Text) / 24;
                dos.writeByte((sbyte)mapWidth);
                dos.writeByte((sbyte)mapHeight);

                for (int y = 0; y < mapHeight; y++)
                {
                    for (int x = 0; x < mapWidth; x++)
                    {
                        PictureBox pb = (PictureBox)Task.Controls.Find($"pictureBox{y * mapWidth + x + 1}", false)[0];
                        LayerInfo layerInfo = (LayerInfo)pb.Tag;

                        if (layerInfo.TileLayer != null)
                        {
                            int index = Array.FindIndex(Datagame.smallImagesWithIds, img => img.Image == layerInfo.TileLayer);
                            dos.writeByte((sbyte)index);
                        }
                        else
                        {
                            dos.writeByte((sbyte)(endLine + endLine2));
                        }
                    }
                }

                for (int y = 0; y < mapHeight; y++)
                {
                    for (int x = 0; x < mapWidth; x++)
                    {
                        PictureBox pb = (PictureBox)Task.Controls.Find($"pictureBox{y * mapWidth + x + 1}", false)[0];
                        LayerInfo layerInfo = (LayerInfo)pb.Tag;

                        if (layerInfo.TileTopLayer != null)
                        {
                            dos.writeByte((sbyte)(x));
                            dos.writeByte((sbyte)(y));
                            dos.writeByte(1);
                            dos.writeByte(1);
                            int index = Array.FindIndex(Datagame.smallImagesWithIds, img => img.Image == layerInfo.TileTopLayer);
                            dos.writeByte((sbyte)index);
                        }
                    }
                }
                dos.writeByte((sbyte)(endLine + endLine2));

                for (int y = 0; y < mapHeight; y++)
                {
                    for (int x = 0; x < mapWidth; x++)
                    {
                        PictureBox pb = (PictureBox)Task.Controls.Find($"pictureBox{y * mapWidth + x + 1}", false)[0];
                        LayerInfo layerInfo = (LayerInfo)pb.Tag;

                        if (layerInfo.TileTop2Layer != null)
                        {
                            dos.writeByte((sbyte)x);
                            dos.writeByte((sbyte)y);
                            int index = Array.FindIndex(Datagame.smallImagesWithIds, img => img.Image == layerInfo.TileTop2Layer);
                            dos.writeByte((sbyte)index);
                        }
                    }
                }
                dos.writeByte((sbyte)(endLine + endLine2));
                for (int y = 0; y < mapHeight; y++)
                {
                    for (int x = 0; x < mapWidth; x++)
                    {
                        PictureBox pb = (PictureBox)Task.Controls.Find($"pictureBox{y * mapWidth + x + 1}", false)[0];
                        LayerInfo layerInfo = (LayerInfo)pb.Tag;

                        if (layerInfo.TreeLayer != null)
                        {
                            dos.writeByte((sbyte)x);
                            dos.writeByte((sbyte)y);
                            int index = Array.FindIndex(Datagame.TreeImageId, img => img.Image == layerInfo.TreeLayer);
                            dos.writeByte((sbyte)index);
                        }
                    }
                }
                dos.writeByte((sbyte)(endLine + endLine2));

                dos.writeByte(0);

                dos.writeByte(0);

                dos.writeByte(0);

                File.WriteAllBytes(filePath, dos.toByteArray());

                MessageBox.Show("Map exported successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting map: " + ex.Message);
            }
        }
        private void clean_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtW.Text, out _) && int.TryParse(txtH.Text, out _))
            {
                create(int.Parse(txtH.Text) / 24, int.Parse(txtW.Text) / 24);
            }
            Task.Controls.Remove(contactpanel);
        }
        private bool contactrue;
        ContactPanel contactpanel;
        private void contact_Click(object sender, EventArgs e)
        {
            if (contactrue == false)
            {
                txtH.Text = 10.ToString();
                txtW.Text = 10.ToString();
                contactpanel = new ContactPanel();
                Task.Controls.Add(contactpanel);
                contactpanel.Location = new Point(0, 0);
                contactrue = true;
            }
            else
            {
                Task.Controls.Remove(contactpanel);
                contactrue = false;
            }
        }

        private void CloseButton_MouseMove(object sender, MouseEventArgs e)
        {
            CloseButton.BackColor = Color.Red;
            CloseButton.ForeColor = Color.White;
        }

        private void CloseButton_MouseLeave(object sender, EventArgs e)
        {
            CloseButton.BackColor = Color.FromArgb(224, 224, 224);
            CloseButton.ForeColor = Color.Black;
        }

        private void MinisizeButton_MouseMove(object sender, MouseEventArgs e)
        {
            MinisizeButton.BackColor = Color.LightSkyBlue;
            MinisizeButton.ForeColor = Color.White;
        }

        private void MinisizeButton_MouseLeave(object sender, EventArgs e)
        {
            MinisizeButton.BackColor = Color.FromArgb(224, 224, 224);
            MinisizeButton.ForeColor = Color.Black;
        }

        private void ChangeByte_Click(object sender, EventArgs e)
        {

        }

        private void ButtonMenu_MouseMove(object sender, MouseEventArgs e)
        {
            toolTipShow("Inport Map", inport.Location.X, inport.Location.Y);
        }

        private void DrawMob_MouseMove(object sender, MouseEventArgs e)
        {
            toolTipShow("Draw Mob", DrawMobbt.Location.X, DrawMobbt.Location.Y);
        }

        private void EditImage_MouseMove(object sender, MouseEventArgs e)
        {
            toolTipShow("Edit Image", EditImage.Location.X, EditImage.Location.Y);
        }

        private void ButtonMenu_MouseLeave(object sender, EventArgs e)
        {
            if (toolTipForm != null)
            {
                toolTipForm.Hide();
            }
        }
        TipButton toolTipForm;

        public void toolTipShow(string name, int x, int y)
        {
            if (toolTipForm == null)
            {
                toolTipForm = new TipButton();
            }

            if (toolTipForm.Visible == false)
            {
                Point screenCenter = new Point(Screen.PrimaryScreen.Bounds.Width / 2, Screen.PrimaryScreen.Bounds.Height / 2);
                Point imageLocation = new Point(this.Location.X + MenuButton.Location.X + x + 55, this.Location.Y + MenuButton.Location.Y + y + 5);

                toolTipForm.ShowName(imageLocation);
                toolTipForm.addText(name);
            }
        }


        private void contact_MouseMove(object sender, MouseEventArgs e)
        {
            toolTipShow("Contact", contact.Location.X, contact.Location.Y);
        }

        private void clean_MouseMove(object sender, MouseEventArgs e)
        {
            toolTipShow("Clean Map", clean.Location.X, clean.Location.Y);
        }

        private void export_MouseMove(object sender, MouseEventArgs e)
        {
            toolTipShow("Export Map", export.Location.X, export.Location.Y);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            // Ẩn/hiện TileLayer
            foreach (Control control in Task.Controls)
            {
                if (control is PictureBox pb)
                {
                    LayerInfo layerInfo = (LayerInfo)pb.Tag;
                    if (layerInfo.TileLayer != null)
                    {
                        pb.Invalidate();
                    }
                }
            }
            Task.Invalidate();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            // Ẩn/hiện TileTopLayer
            foreach (Control control in Task.Controls)
            {
                if (control is PictureBox pb)
                {
                    LayerInfo layerInfo = (LayerInfo)pb.Tag;
                    if (layerInfo.TileTopLayer != null)
                    {
                        pb.Invalidate();
                    }
                }
            }
            Task.Invalidate();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            // Ẩn/hiện TileTop2Layer
            foreach (Control control in Task.Controls)
            {
                if (control is PictureBox pb)
                {
                    LayerInfo layerInfo = (LayerInfo)pb.Tag;
                    if (layerInfo.TileTop2Layer != null)
                    {
                        pb.Invalidate();
                    }
                }
            }
            Task.Invalidate();
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            // Ẩn/hiện TreeLayer
            foreach (Control control in Task.Controls)
            {
                if (control is PictureBox pb)
                {
                    LayerInfo layerInfo = (LayerInfo)pb.Tag;
                    if (layerInfo.TreeLayer != null)
                    {
                        pb.Invalidate();
                    }
                }
            }
            Task.Invalidate();
        }
        DrawMob drawMob;

        private void EditImage_Click(object sender, EventArgs e)
        {
            EditImage edit = new EditImage();
            edit.Show();
        }

        private void Task_Scroll(object sender, ScrollEventArgs e)
        {
            Task.Invalidate();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!drawMob.Visible)
            {
                this.Show();
                if (this.Opacity < 1)
                {
                    this.Opacity += 0.2;
                } 
                else
                {
                    timer1.Stop();
                }
            }
        }

        private void DrawMobbt_Click(object sender, EventArgs e)
        {
            drawMob = new DrawMob();
            drawMob.Show();
            this.Hide();
            timer1.Start();
            this.Opacity = 0;
        }

    }
}
