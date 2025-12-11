using Newtonsoft.Json;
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
using ToolDrawMapKPAH.Class;
using ToolDrawMapKPAH.Usercontrols;
using static ToolDrawMapKPAH.DrawMob;

namespace ToolDrawMapKPAH
{
    public partial class DrawMob : Form
    {
        private BackgroundWorker mapLoader;
        public DrawMob()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            ShowMap.AllowDrop = true;
            ShowMap.MouseMove += ShowMap_MouseMove;
            ShowMap.MouseClick += ShowMap_MouseClick;

            // Add these lines
            pictureBox1.AllowDrop = true;
            pictureBox1.DragEnter += PictureBox1_DragEnter;
            pictureBox1.DragDrop += PictureBox1_DragDrop;
        }

        public class JsonData
        {
            public int idJson { get; set; }
            public int type { get; set; }
            public int id { get; set; }
            public int catagory { get; set; }
            public int x { get; set; }
            public int y { get; set; }
            public int isNewMonster { get; set; }
            public int isThanThu { get; set; }
            public int level { get; set; }
            public int maxHp { get; set; }
            public int timeLive { get; set; }
        }
        private List<JsonData> JsonDatas = new List<JsonData>();

        public class MobListById
        {
            public int type { get; set; }
            public int catagory { get; set; }
            public int isNewMonster { get; set; }
            public int isthanthu { get; set; }
            public int lv { get; set; }
            public int move { get; set; }
            public int speed { get; set; }
            public int plate { get; set; }
            public int splate { get; set; }
            public int hpMax { get; set; }
            public int timeLive { get; set; }
            public string name { get; set; }
            public Image Image { get; set; }
            public int x { get; set; }
            public int y { get; set; }
        }

        private MobListById[] DataMob;

        /*tempMob là data của mob chứa các thông tin của mob 
        đọc sẽ add thông tin vào trong MobListById và từ plate lấy image trong plate theo thư mục splate
        khi kéo mob vào map add mob vào list mod*/

        private void label3_MouseMove(object sender, MouseEventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                label.BackColor = Color.Black;
            }
        }

        private void label3_MouseLeave(object sender, EventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                label.BackColor = Color.FromArgb(64, 64, 64);
            }
        }

        private void label2_MouseLeave(object sender, EventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                label.BackColor = Color.FromArgb(224, 224, 224);
                label.ForeColor = Color.Black;
            }
        }

        private void label1_MouseMove(object sender, MouseEventArgs e)
        {
            label1.ForeColor = Color.White;
            label1.BackColor = Color.Red;
        }

        private void label2_MouseMove(object sender, MouseEventArgs e)
        {
            label2.ForeColor = Color.White;
            label2.BackColor = Color.LightSkyBlue;
        }

        private List<TileInfo> tilesToDraw = new List<TileInfo>();
        private class TileInfo
        {
            public int X { get; set; }
            public int Y { get; set; }
            public int Index { get; set; }
        }
        private List<TileTopInfo> tilesTopToDraw = new List<TileTopInfo>();
        private class TileTopInfo
        {
            public int X { get; set; }
            public int Y { get; set; }
            public int Index { get; set; }
        }
        private List<TileTopTopInfo> tilesTopTopToDraw = new List<TileTopTopInfo>();
        private class TileTopTopInfo
        {
            public int X { get; set; }
            public int Y { get; set; }
            public int Index { get; set; }
        }
        private List<TreeInfo> treesToDraw = new List<TreeInfo>();
        private class TreeInfo
        {
            public int X { get; set; }
            public int Y { get; set; }
            public int Index { get; set; }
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
        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                lastLocation = e.Location;
                this.Opacity = 0.8;
            }
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isMouseDown = false;
                this.Opacity = 1;
            }
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Location = new Point(
                    (Location.X - lastLocation.X) + e.X,
                    (Location.Y - lastLocation.Y) + e.Y);

                Update();
            }
        }
        MobItem mobItem;
        private void DrawMob_Load(object sender, EventArgs e)
        {

            ShowMobPanel();
            addListMob();
        }

        private void addListMob()
        {

        }

        public class TempMob
        {
            public int type { get; set; }
            public int catagory { get; set; }
            public int isnewmonster { get; set; }
            public int isThanthu { get; set; }
            public int lv { get; set; }
            public int moveType { get; set; }
            public int speed { get; set; }
            public int palate { get; set; }
            public int spalate { get; set; }
            public int maxhp { get; set; }
            public int timeLive { get; set; }
            public string name { get; set; }
        }

        private void ShowMobPanel()
        {
            string directoryPath = "res/TempMobs";
            var jsonFiles = Directory.GetFiles(directoryPath, "*.json");
            DataMob = new MobListById[jsonFiles.Length];

            for (int i = 0; i < jsonFiles.Length; i++)
            {
                string json = File.ReadAllText(jsonFiles[i]);
                var tempMob = JsonConvert.DeserializeObject<TempMob>(json);

                DataMob[i] = new MobListById
                {
                    type = tempMob.type,
                    catagory = tempMob.catagory,
                    isNewMonster = tempMob.isnewmonster,
                    isthanthu = tempMob.isThanthu,
                    lv = tempMob.lv,
                    move = tempMob.moveType,
                    speed = tempMob.speed,
                    plate = tempMob.palate,
                    splate = tempMob.spalate,
                    hpMax = tempMob.maxhp,
                    timeLive = tempMob.timeLive,
                    name = tempMob.name,
                    Image = LoadImage(tempMob.palate, tempMob.spalate),


                };

                AddMobToPanel(DataMob[i]);
            }
        }
        private int id;
        private Image LoadImage(int palate, int spalate)
        {
            string imagePath = $"res/Sprites/{spalate}/{palate}.png";
            if (File.Exists(imagePath))
            {
                return Image.FromFile(imagePath);
            }
            return null;
        }
        private MobListById selectedMob = null;

        private void AddMobToPanel(MobListById mob)
        {
            PictureBox pictureBox = new PictureBox
            {
                Image = mob.Image,
                Size = new Size(30, 30),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(10, ShowMob.Controls.Count * 110),
                Name = mob.name,
                Tag = mob
            };
            pictureBox.Click += PictureBox_Click;
            ShowMob.Controls.Add(pictureBox);
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            enterLv = new Form();
            enterLv.Size = new Size(200, 140);
            enterLv.FormBorderStyle = FormBorderStyle.None;
            enterLv.StartPosition = FormStartPosition.CenterScreen;

            taskForm = new Panel();
            taskForm.Location = new Point(0, 0);
            taskForm.Size = new Size(200, 30);
            enterLv.Controls.Add(taskForm);

            closeButton = new Label();
            closeButton.AutoSize = false;
            closeButton.Size = new Size(30, 30);
            closeButton.Text = "X";
            closeButton.TextAlign = ContentAlignment.MiddleCenter;
            closeButton.Location = new Point(170, 0);
            closeButton.Click += CloseButton_Click;

            minisizeButon = new Label();
            minisizeButon.AutoSize = false;
            minisizeButon.Size = new Size(30, 30);
            minisizeButon.Text = "--";
            minisizeButon.TextAlign = ContentAlignment.MiddleCenter;
            minisizeButon.Location = new Point(140, 0);
            minisizeButon.Click += MinisizeButon_Click;

            taskForm.Controls.Add(closeButton);
            taskForm.Controls.Add(minisizeButon);

            leveInput = new TextBox();
            leveInput.Size = new Size(170, 30);
            leveInput.Text = "Hp Max";
            leveInput.Location = new Point(15, 50);
            enterLv.Controls.Add(leveInput);

            leveInput2 = new TextBox();
            leveInput2.Text = "Lv";
            leveInput2.Size = new Size(170, 30);
            leveInput2.Location = new Point(15, 80);
            enterLv.Controls.Add(leveInput2);

            okButton = new Button();
            okButton.Size = new Size(170, 30);
            okButton.Text = "OK";
            okButton.Location = new Point(15, 110);
            okButton.Click += OkButton_Click1; ;
            enterLv.Controls.Add(okButton);

            enterLv.Show();

            var pb = (PictureBox)sender;
            selectedMob = pb.Tag as MobListById;
            // Optionally, you can visually indicate which mob is selected
            foreach (Control control in ShowMob.Controls)
            {
                if (control is PictureBox picBox)
                {
                    picBox.BorderStyle = (picBox == pb) ? BorderStyle.FixedSingle : BorderStyle.None;
                }
            }
        }
        private void OkButton_Click1(object sender, EventArgs e)
        {
            selectedMob.hpMax = int.Parse(leveInput.Text);
            selectedMob.lv = int.Parse(leveInput2.Text);
            enterLv.Close();
        }

        private void ShowMap_MouseMove(object sender, MouseEventArgs e)
        {
            if (selectedMob != null && e.Button == MouseButtons.None)
            {
                ShowMap.Cursor = Cursors.Cross;
            }
            else
            {
                ShowMap.Cursor = Cursors.Default;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.P && selectedMob != null)
            {
                Point cursorPos = ShowMap.PointToClient(Cursor.Position);
                CreateNewMobPictureBox(cursorPos);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void CreateNewMobPictureBox(Point location)
        {
            if (selectedMob != null)
            {
                PictureBox newPb = new PictureBox
                {
                    Image = selectedMob.Image,
                    SizeMode = PictureBoxSizeMode.AutoSize,
                    BackColor = Color.Transparent,
                    Name = id.ToString() + " " + selectedMob.name,
                    Tag = selectedMob,
                    Location = location
                };

                mobItem = new MobItem();
                mobItem.Name = id.ToString() + " " + selectedMob.name;
                mobItem.getMobItem(location.X + ":" + location.Y, newPb.Image, newPb.Name);
                ListMob.Controls.Add(mobItem);
                id++;

                ShowMap.Controls.Add(newPb);

                newPb.MouseDown += NewPb_MouseDown;
                newPb.MouseMove += NewPb_MouseMove;
                newPb.MouseUp += NewPb_MouseUp;
            }
        }

        // Make sure to add this event handler to your form
        private void ShowMap_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && selectedMob != null)
            {
                CreateNewMobPictureBox(e.Location);
            }
        }

        private bool isDragging = false;
        private Point lastMousePos;

        private void NewPb_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastMousePos = e.Location;
            }
        }

        private void NewPb_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                PictureBox pb = (PictureBox)sender;
                int deltaX = e.X - lastMousePos.X;
                int deltaY = e.Y - lastMousePos.Y;
                pb.Left += deltaX;
                pb.Top += deltaY;

                UpdateMobItemCoordinates(pb);

            }
        }

        private void UpdateMobItemCoordinates(PictureBox pb)
        {
            foreach (Control control in ListMob.Controls)
            {
                if (control is MobItem mobItem && mobItem.Name == pb.Name)
                {
                    mobItem.UpdateCoordinates(pb.Left + ":" + pb.Top);
                    if (pb.Left >= -45 && pb.Left <= -25)
                    {
                        if (pb.Top <= 64 && pb.Top >= 40)
                        {
                            ListMob.Controls.Remove(mobItem);
                            ShowMap.Controls.Remove(pb);
                        }
                    }
                    break;
                }
            }
        }

        private void RemoveMobAndItem(PictureBox pb)
        {
            foreach (Control control in ListMob.Controls)
            {
                if (control is MobItem mobItem && mobItem.Name == pb.Name)
                {
                    ListMob.Controls.Remove(mobItem);
                    break;
                }
            }

            pb.Dispose();
        }

        private void NewPb_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        Form enterLv;
        Panel taskForm;
        Label closeButton;
        Label minisizeButon;
        TextBox leveInput;
        TextBox leveInput2;
        Button okButton;
        private void label3_Click(object sender, EventArgs e)
        {
            enterLv = new Form();
            enterLv.Size = new Size(200, 140);
            enterLv.FormBorderStyle = FormBorderStyle.None;
            enterLv.StartPosition = FormStartPosition.CenterScreen;

            taskForm = new Panel();
            taskForm.Location = new Point(0, 0);
            taskForm.Size = new Size(200, 30);
            enterLv.Controls.Add(taskForm);

            closeButton = new Label();
            closeButton.AutoSize = false;
            closeButton.Size = new Size(30, 30);
            closeButton.Text = "X";
            closeButton.TextAlign = ContentAlignment.MiddleCenter;
            closeButton.Location = new Point(170, 0);
            closeButton.Click += CloseButton_Click;

            minisizeButon = new Label();
            minisizeButon.AutoSize = false;
            minisizeButon.Size = new Size(30, 30);
            minisizeButon.Text = "--";
            minisizeButon.TextAlign = ContentAlignment.MiddleCenter;
            minisizeButon.Location = new Point(140, 0);
            minisizeButon.Click += MinisizeButon_Click;

            taskForm.Controls.Add(closeButton);
            taskForm.Controls.Add(minisizeButon);

            leveInput = new TextBox();
            leveInput.Text = "Lv";
            leveInput.Size = new Size(170, 30);
            leveInput.Location = new Point(15, 50);
            enterLv.Controls.Add(leveInput);

            okButton = new Button();
            okButton.Size = new Size(170, 30);
            okButton.Text = "OK";
            okButton.Location = new Point(15, 80);
            okButton.Click += OkButton_Click;
            enterLv.Controls.Add(okButton);

            enterLv.Show();
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            openFileDialog1.Title = "Select an Image File";
            openFileDialog1.Filter = "All files (*.*)|*.*";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string filename = openFileDialog1.FileName;
                int.TryParse(leveInput.Text, out int value);
                loadMapx(value, ReadAllSBytes(filename));
                enterLv.Close();
            }
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            enterLv.Close();
        }

        private void MinisizeButon_Click(object sender, EventArgs e)
        {
            enterLv.WindowState = FormWindowState.Minimized;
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

        public void loadMapx(int level, sbyte[] byteMap)
        {
            try
            {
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
                ShowMap.Size = new Size(mapWidth * 16, mapHeight * 16);
                Tilemap.pxw = mapWidth << 4;
                Tilemap.pxh = mapHeight << 4;
                Tilemap.map = new short[mapWidth * mapHeight];
                Tilemap.tileTop.clear();
                Tilemap.type = new int[mapWidth * mapHeight];

                for (int j = 0; j < mapWidth * mapHeight; j++)
                {
                    Tilemap.map[j] = (short)dataInputStream.read();
                    if (Tilemap.typeOfTile == null)
                    {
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
                    if (Tilemap.map[j] >= 0 && Tilemap.map[j] < Datagame.smallImagesWithIds.Length && Datagame.smallImagesWithIds[Tilemap.map[j]] != null)
                    {
                        int row = j / mapWidth;
                        int col = j % mapWidth;

                        tilesToDraw.Add(new TileInfo { X = col * 16, Y = row * 16, Index = Tilemap.map[j] });

                    }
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
                                if (index >= 0 && index < Datagame.smallImagesWithIds.Length && Datagame.smallImagesWithIds[index] != null)
                                {
                                    tilesTopToDraw.Add(new TileTopInfo { X = j * 16, Y = i * 16, Index = index });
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
                        if (index >= 0 && index < Datagame.smallImagesWithIds.Length && Datagame.smallImagesWithIds[index] != null)
                        {
                            tilesTopTopToDraw.Add(new TileTopTopInfo { X = x * 16, Y = y * 16, Index = index });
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

                    if (x >= 0 && x < Datagame.TreeImageId.Length && Datagame.TreeImageId[x] != null)
                    {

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
                }

                int numNPCs = dataInputStream.read();
                for (int i = 0; i < numNPCs; i++)
                {
                    int npcType = dataInputStream.read();
                    int npcX = dataInputStream.read();
                    int npcY = dataInputStream.read();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading map: " + ex.Message);
            }
        }

        private void ShowMap_Paint(object sender, PaintEventArgs e)
        {
            foreach (var tile in tilesToDraw)
            {
                if (tile.Index >= 0 && tile.Index < Datagame.smallImagesWithIds.Length && Datagame.smallImagesWithIds[tile.Index] != null)
                {
                    e.Graphics.DrawImage(Datagame.smallImagesWithIds[tile.Index].Image, tile.X, tile.Y, 16, 16);
                }
            }
            foreach (var tile in tilesTopToDraw)
            {
                if (tile.Index >= 0 && tile.Index < Datagame.smallImagesWithIds.Length && Datagame.smallImagesWithIds[tile.Index] != null)
                {
                    e.Graphics.DrawImage(Datagame.smallImagesWithIds[tile.Index].Image, tile.X, tile.Y, 16, 16);
                }
            }
            foreach (var tile in tilesTopTopToDraw)
            {
                if (tile.Index >= 0 && tile.Index < Datagame.smallImagesWithIds.Length && Datagame.smallImagesWithIds[tile.Index] != null)
                {
                    e.Graphics.DrawImage(Datagame.smallImagesWithIds[tile.Index].Image, tile.X, tile.Y, 16, 16);
                }
            }

        }

        private void label7_Click(object sender, EventArgs e)
        {
            ShowMap.Controls.Clear();
            ListMob.Controls.Clear();
            id = 0;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            pictureBox1.BackColor = Color.Red;
        }

        private void PictureBox1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(PictureBox)))
            {
                e.Effect = DragDropEffects.Move;
            }
        }

        private void PictureBox1_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(PictureBox)))
            {
                PictureBox draggedPb = (PictureBox)e.Data.GetData(typeof(PictureBox));
                RemoveMobAndItem(draggedPb);
            }
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pictureBox1.BackColor = Color.Gray;
        }

        /*[4,0,1,608,112,0,-1,4,650,6000]
        type, id, catagory, x, y, isnewmonster, isthanthu, level, maxhp, timelive

        {"type":1,"catagory":1,"isnewmonster":0,"isThanthu":-1,"lv":-1,"moveType":1,"speed":2,"palate":1,"spalate":0,"maxhp":200,"timeLive":6000,"name":"Nhím"}*/
        private void label4_Click(object sender, EventArgs e)
        {
            int pictureBoxCount = -1;

            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedPath = folderBrowserDialog.SelectedPath;

                    foreach (Control control in ShowMap.Controls)
                    {
                        if (control is PictureBox pictureBox)
                        {
                            pictureBoxCount++;

                            StringBuilder messageBuilder = new StringBuilder();

                            if (pictureBox.Tag is MobListById mobData)
                            {
                                messageBuilder.AppendLine("[" + mobData.type + "," + pictureBoxCount + "," + mobData.catagory + "," + pictureBox.Location.X + "," + pictureBox.Location.Y + "," + mobData.isNewMonster + "," + mobData.isthanthu + "," + mobData.lv + "," + mobData.hpMax + "," + mobData.timeLive + "]");
                                messageBuilder.AppendLine();
                            }
                            else
                            {
                                messageBuilder.AppendLine();
                            }

                            string message = messageBuilder.ToString();
                            string filePath = Path.Combine(selectedPath, $"{pictureBoxCount}");

                            File.WriteAllText(filePath, message);
                        }
                    }

                    MessageBox.Show("Files have been saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
