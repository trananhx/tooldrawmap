using System.Drawing.Drawing2D;
using System.Drawing;
using System.Windows.Forms;
using System;

namespace ToolDrawMapKPAH.Usercontrols
{
    partial class ButtonTool
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ButtonTool
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "ButtonTool";
            this.Size = new System.Drawing.Size(50, 50);
            this.SizeChanged += new System.EventHandler(this.ButtonTool_SizeChanged);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ButtonTool_Paint);
            this.MouseLeave += new System.EventHandler(this.ButtonTool_MouseLeave);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ButtonTool_MouseMove);
            this.ResumeLayout(false);

        }

        
        private void ButtonTool_SizeChanged(object sender, EventArgs e)
        {
            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddEllipse(this.ClientRectangle);
                this.Region = new System.Drawing.Region(path);
            }
        }


        #endregion

        private PictureBox pictureBox1;
    }
}
