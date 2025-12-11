namespace ToolDrawMapKPAH
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.MinisizeButton = new System.Windows.Forms.Label();
            this.CloseButton = new System.Windows.Forms.Label();
            this.Task = new System.Windows.Forms.Panel();
            this.MenuButton = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ListTree = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.IdTile = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ShowTree = new System.Windows.Forms.FlowLayoutPanel();
            this.ShowImage = new System.Windows.Forms.FlowLayoutPanel();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtH = new System.Windows.Forms.TextBox();
            this.txtW = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.buttonTool2 = new ToolDrawMapKPAH.Usercontrols.ButtonTool();
            this.buttonTool1 = new ToolDrawMapKPAH.Usercontrols.ButtonTool();
            this.DrawMobbt = new ToolDrawMapKPAH.Usercontrols.ButtonTool();
            this.EditImage = new ToolDrawMapKPAH.Usercontrols.ButtonTool();
            this.contact = new ToolDrawMapKPAH.Usercontrols.ButtonTool();
            this.clean = new ToolDrawMapKPAH.Usercontrols.ButtonTool();
            this.export = new ToolDrawMapKPAH.Usercontrols.ButtonTool();
            this.inport = new ToolDrawMapKPAH.Usercontrols.ButtonTool();
            this.panel1.SuspendLayout();
            this.MenuButton.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            this.panel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel1.Controls.Add(this.MinisizeButton);
            this.panel1.Controls.Add(this.CloseButton);
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1607, 20);
            this.panel1.TabIndex = 0;
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel_MouseDown);
            this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel_MouseMove);
            this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel_MouseUp);
            // 
            // MinisizeButton
            // 
            this.MinisizeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinisizeButton.ForeColor = System.Drawing.Color.Black;
            this.MinisizeButton.Location = new System.Drawing.Point(1566, 0);
            this.MinisizeButton.Name = "MinisizeButton";
            this.MinisizeButton.Size = new System.Drawing.Size(20, 20);
            this.MinisizeButton.TabIndex = 1;
            this.MinisizeButton.Text = "--";
            this.MinisizeButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.MinisizeButton.Click += new System.EventHandler(this.MinisizeButton_Click);
            this.MinisizeButton.MouseLeave += new System.EventHandler(this.MinisizeButton_MouseLeave);
            this.MinisizeButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MinisizeButton_MouseMove);
            // 
            // CloseButton
            // 
            this.CloseButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CloseButton.ForeColor = System.Drawing.Color.Black;
            this.CloseButton.Location = new System.Drawing.Point(1587, 0);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(20, 20);
            this.CloseButton.TabIndex = 0;
            this.CloseButton.Text = "X";
            this.CloseButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CloseButton.Click += new System.EventHandler(this.CloseButton_Click);
            this.CloseButton.MouseLeave += new System.EventHandler(this.CloseButton_MouseLeave);
            this.CloseButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.CloseButton_MouseMove);
            // 
            // Task
            // 
            this.Task.AutoScroll = true;
            this.Task.BackColor = System.Drawing.Color.White;
            this.Task.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Task.Location = new System.Drawing.Point(60, 46);
            this.Task.Name = "Task";
            this.Task.Size = new System.Drawing.Size(1220, 796);
            this.Task.TabIndex = 1;
            this.Task.Scroll += new System.Windows.Forms.ScrollEventHandler(this.Task_Scroll);
            this.Task.Paint += new System.Windows.Forms.PaintEventHandler(this.Task_Paint);
            this.Task.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Task_MouseMove);
            this.Task.Move += new System.EventHandler(this.Task_Move);
            // 
            // MenuButton
            // 
            this.MenuButton.BackColor = System.Drawing.Color.White;
            this.MenuButton.Controls.Add(this.DrawMobbt);
            this.MenuButton.Controls.Add(this.EditImage);
            this.MenuButton.Controls.Add(this.label1);
            this.MenuButton.Controls.Add(this.contact);
            this.MenuButton.Controls.Add(this.clean);
            this.MenuButton.Controls.Add(this.export);
            this.MenuButton.Controls.Add(this.inport);
            this.MenuButton.Controls.Add(this.pictureBox7);
            this.MenuButton.Location = new System.Drawing.Point(0, 20);
            this.MenuButton.Name = "MenuButton";
            this.MenuButton.Size = new System.Drawing.Size(60, 822);
            this.MenuButton.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(1, 792);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 27);
            this.label1.TabIndex = 11;
            this.label1.Text = "Ver: 0.0.1";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // pictureBox7
            // 
            this.pictureBox7.BackColor = System.Drawing.Color.White;
            this.pictureBox7.Image = global::ToolDrawMapKPAH.Properties.Resources.MediumPurpleLogo;
            this.pictureBox7.Location = new System.Drawing.Point(5, 0);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(50, 50);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox7.TabIndex = 6;
            this.pictureBox7.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.groupBox2);
            this.panel3.Controls.Add(this.groupBox1);
            this.panel3.Controls.Add(this.IdTile);
            this.panel3.Controls.Add(this.buttonTool2);
            this.panel3.Controls.Add(this.buttonTool1);
            this.panel3.Controls.Add(this.pictureBox1);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Location = new System.Drawing.Point(1279, 20);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(328, 822);
            this.panel3.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ListTree);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.Black;
            this.groupBox2.Location = new System.Drawing.Point(105, 8);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(215, 227);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "List Tree";
            // 
            // ListTree
            // 
            this.ListTree.AutoScroll = true;
            this.ListTree.BackColor = System.Drawing.Color.White;
            this.ListTree.Location = new System.Drawing.Point(6, 20);
            this.ListTree.Name = "ListTree";
            this.ListTree.Size = new System.Drawing.Size(205, 200);
            this.ListTree.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.checkBox5);
            this.groupBox1.Controls.Add(this.checkBox4);
            this.groupBox1.Controls.Add(this.checkBox3);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.checkBox2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(3, 8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(97, 227);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Show";
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox5.ForeColor = System.Drawing.Color.Black;
            this.checkBox5.Location = new System.Drawing.Point(3, 45);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(87, 20);
            this.checkBox5.TabIndex = 12;
            this.checkBox5.Text = "Tile map";
            this.checkBox5.UseVisualStyleBackColor = true;
            this.checkBox5.CheckedChanged += new System.EventHandler(this.checkBox5_CheckedChanged);
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox4.ForeColor = System.Drawing.Color.Black;
            this.checkBox4.Location = new System.Drawing.Point(3, 123);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(59, 20);
            this.checkBox4.TabIndex = 11;
            this.checkBox4.Text = "Tree";
            this.checkBox4.UseVisualStyleBackColor = true;
            this.checkBox4.CheckedChanged += new System.EventHandler(this.checkBox4_CheckedChanged);
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox3.ForeColor = System.Drawing.Color.Black;
            this.checkBox3.Location = new System.Drawing.Point(3, 97);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(93, 20);
            this.checkBox3.TabIndex = 10;
            this.checkBox3.Text = "Tile Top2";
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox1.ForeColor = System.Drawing.Color.Black;
            this.checkBox1.Location = new System.Drawing.Point(3, 19);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(96, 20);
            this.checkBox1.TabIndex = 5;
            this.checkBox1.Text = "Show Line";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox2.ForeColor = System.Drawing.Color.Black;
            this.checkBox2.Location = new System.Drawing.Point(3, 71);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(85, 20);
            this.checkBox2.TabIndex = 9;
            this.checkBox2.Text = "Tile Top";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // IdTile
            // 
            this.IdTile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IdTile.ForeColor = System.Drawing.Color.Black;
            this.IdTile.Location = new System.Drawing.Point(63, 774);
            this.IdTile.Name = "IdTile";
            this.IdTile.Size = new System.Drawing.Size(206, 35);
            this.IdTile.TabIndex = 4;
            this.IdTile.Text = "ID Tile Set";
            this.IdTile.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ToolDrawMapKPAH.Properties.Resources.Office__18_;
            this.pictureBox1.Location = new System.Drawing.Point(12, 723);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(31, 31);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Black;
            this.panel4.Controls.Add(this.label4);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Controls.Add(this.ShowTree);
            this.panel4.Controls.Add(this.ShowImage);
            this.panel4.Location = new System.Drawing.Point(3, 238);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(320, 479);
            this.panel4.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(4, 274);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Tile";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(4, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(313, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Tree";
            // 
            // ShowTree
            // 
            this.ShowTree.AutoScroll = true;
            this.ShowTree.BackColor = System.Drawing.Color.White;
            this.ShowTree.Location = new System.Drawing.Point(3, 24);
            this.ShowTree.Name = "ShowTree";
            this.ShowTree.Size = new System.Drawing.Size(314, 245);
            this.ShowTree.TabIndex = 1;
            // 
            // ShowImage
            // 
            this.ShowImage.AutoScroll = true;
            this.ShowImage.BackColor = System.Drawing.Color.White;
            this.ShowImage.Location = new System.Drawing.Point(3, 293);
            this.ShowImage.Name = "ShowImage";
            this.ShowImage.Size = new System.Drawing.Size(314, 182);
            this.ShowImage.TabIndex = 0;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "tile",
            "tree",
            "tile top",
            "tile top top"});
            this.comboBox1.Location = new System.Drawing.Point(153, 2);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(116, 21);
            this.comboBox1.TabIndex = 9;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(69, 6);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(15, 15);
            this.label12.TabIndex = 8;
            this.label12.Text = "X";
            // 
            // txtH
            // 
            this.txtH.Location = new System.Drawing.Point(6, 3);
            this.txtH.Name = "txtH";
            this.txtH.Size = new System.Drawing.Size(57, 20);
            this.txtH.TabIndex = 7;
            this.txtH.Text = "480";
            this.txtH.TextChanged += new System.EventHandler(this.txtH_TextChanged);
            // 
            // txtW
            // 
            this.txtW.Location = new System.Drawing.Point(90, 3);
            this.txtW.Name = "txtW";
            this.txtW.Size = new System.Drawing.Size(57, 20);
            this.txtW.TabIndex = 6;
            this.txtW.Text = "320";
            this.txtW.TextChanged += new System.EventHandler(this.txtW_TextChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.comboBox1);
            this.panel2.Controls.Add(this.txtW);
            this.panel2.Controls.Add(this.txtH);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Location = new System.Drawing.Point(60, 20);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1220, 29);
            this.panel2.TabIndex = 3;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // buttonTool2
            // 
            this.buttonTool2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonTool2.BackgroundImage")));
            this.buttonTool2.Location = new System.Drawing.Point(275, 774);
            this.buttonTool2.Name = "buttonTool2";
            this.buttonTool2.Size = new System.Drawing.Size(35, 35);
            this.buttonTool2.TabIndex = 3;
            this.buttonTool2.Click += new System.EventHandler(this.buttonTool2_Click);
            // 
            // buttonTool1
            // 
            this.buttonTool1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonTool1.BackgroundImage")));
            this.buttonTool1.Location = new System.Drawing.Point(22, 774);
            this.buttonTool1.Name = "buttonTool1";
            this.buttonTool1.Size = new System.Drawing.Size(35, 35);
            this.buttonTool1.TabIndex = 2;
            this.buttonTool1.Click += new System.EventHandler(this.buttonTool1_Click);
            // 
            // DrawMobbt
            // 
            this.DrawMobbt.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("DrawMobbt.BackgroundImage")));
            this.DrawMobbt.Location = new System.Drawing.Point(5, 310);
            this.DrawMobbt.Name = "DrawMobbt";
            this.DrawMobbt.Size = new System.Drawing.Size(50, 50);
            this.DrawMobbt.TabIndex = 15;
            this.DrawMobbt.Click += new System.EventHandler(this.DrawMobbt_Click);
            this.DrawMobbt.MouseLeave += new System.EventHandler(this.ButtonMenu_MouseLeave);
            this.DrawMobbt.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DrawMob_MouseMove);
            // 
            // EditImage
            // 
            this.EditImage.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("EditImage.BackgroundImage")));
            this.EditImage.Location = new System.Drawing.Point(5, 386);
            this.EditImage.Name = "EditImage";
            this.EditImage.Size = new System.Drawing.Size(50, 50);
            this.EditImage.TabIndex = 14;
            this.EditImage.Click += new System.EventHandler(this.EditImage_Click);
            this.EditImage.MouseLeave += new System.EventHandler(this.ButtonMenu_MouseLeave);
            this.EditImage.MouseMove += new System.Windows.Forms.MouseEventHandler(this.EditImage_MouseMove);
            // 
            // contact
            // 
            this.contact.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("contact.BackgroundImage")));
            this.contact.Location = new System.Drawing.Point(5, 462);
            this.contact.Name = "contact";
            this.contact.Size = new System.Drawing.Size(50, 50);
            this.contact.TabIndex = 10;
            this.contact.Click += new System.EventHandler(this.contact_Click);
            this.contact.MouseLeave += new System.EventHandler(this.ButtonMenu_MouseLeave);
            this.contact.MouseMove += new System.Windows.Forms.MouseEventHandler(this.contact_MouseMove);
            // 
            // clean
            // 
            this.clean.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("clean.BackgroundImage")));
            this.clean.Location = new System.Drawing.Point(5, 234);
            this.clean.Name = "clean";
            this.clean.Size = new System.Drawing.Size(50, 50);
            this.clean.TabIndex = 9;
            this.clean.Click += new System.EventHandler(this.clean_Click);
            this.clean.MouseLeave += new System.EventHandler(this.ButtonMenu_MouseLeave);
            this.clean.MouseMove += new System.Windows.Forms.MouseEventHandler(this.clean_MouseMove);
            // 
            // export
            // 
            this.export.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("export.BackgroundImage")));
            this.export.Location = new System.Drawing.Point(5, 158);
            this.export.Name = "export";
            this.export.Size = new System.Drawing.Size(50, 50);
            this.export.TabIndex = 8;
            this.export.Click += new System.EventHandler(this.export_Click);
            this.export.MouseLeave += new System.EventHandler(this.ButtonMenu_MouseLeave);
            this.export.MouseMove += new System.Windows.Forms.MouseEventHandler(this.export_MouseMove);
            // 
            // inport
            // 
            this.inport.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("inport.BackgroundImage")));
            this.inport.Location = new System.Drawing.Point(5, 82);
            this.inport.Name = "inport";
            this.inport.Size = new System.Drawing.Size(50, 50);
            this.inport.TabIndex = 7;
            this.inport.Click += new System.EventHandler(this.inport_Click);
            this.inport.MouseLeave += new System.EventHandler(this.ButtonMenu_MouseLeave);
            this.inport.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ButtonMenu_MouseMove);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1607, 841);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.MenuButton);
            this.Controls.Add(this.Task);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.panel1.ResumeLayout(false);
            this.MenuButton.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            this.panel3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel Task;
        private System.Windows.Forms.Panel MenuButton;
        private System.Windows.Forms.Label MinisizeButton;
        private System.Windows.Forms.Label CloseButton;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Usercontrols.ButtonTool buttonTool2;
        private Usercontrols.ButtonTool buttonTool1;
        private System.Windows.Forms.Label IdTile;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtH;
        private System.Windows.Forms.TextBox txtW;
        private System.Windows.Forms.FlowLayoutPanel ShowImage;
        private Usercontrols.ButtonTool contact;
        private Usercontrols.ButtonTool clean;
        private Usercontrols.ButtonTool export;
        private Usercontrols.ButtonTool inport;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel ShowTree;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox checkBox5;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel ListTree;
        private System.Windows.Forms.ComboBox comboBox1;
        private Usercontrols.ButtonTool DrawMob;
        private Usercontrols.ButtonTool EditImage;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private Usercontrols.ButtonTool DrawMobbt;
        private System.Windows.Forms.Timer timer1;
    }
}

