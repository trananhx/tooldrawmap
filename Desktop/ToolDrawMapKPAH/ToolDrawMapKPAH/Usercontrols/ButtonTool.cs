using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ToolDrawMapKPAH.Usercontrols
{
    public partial class ButtonTool : UserControl
    {
        public ButtonTool()
        {
            InitializeComponent();
        }

        private Image image;

        private Color color1 = System.Drawing.Color.Black;

        private Color color2 = System.Drawing.Color.Black;

        private void ButtonTool_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                this.ClientRectangle,
                color1,
                color2,
                90F);
            e.Graphics.FillEllipse(brush, this.ClientRectangle);

            if (image != null)
            {
                e.Graphics.DrawImage(image, (this.Width - this.Width / 5 * 3) / 2, (this.Height - this.Height / 5 * 3) / 2, this.Width/5*3, this.Height/5*3);  // Adjust the position and size as necessary 16 8
            }
        }

        public void AddButton(Image Image)
        {
            image = Image;
        }

        private void ButtonTool_MouseMove(object sender, MouseEventArgs e)
        {
            /*color2 = System.Drawing.Color.Black;
            color1 = System.Drawing.Color.Black;
            this.Invalidate();*/
            
        }

        private void ButtonTool_MouseLeave(object sender, EventArgs e)
        {
            /*color1 = System.Drawing.Color.Black;
            color2 = System.Drawing.Color.Black;
            
            this.Invalidate();*/
        }
    }
}
