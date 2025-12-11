using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ToolDrawMapKPAH.Usercontrols
{
    public partial class MobItem : UserControl
    {
        public MobItem()
        {
            InitializeComponent();
        }

        public void getMobItem(string id, Image image, string status)
        {
            label1.Text = id.ToString();
            pictureBox1.Image = image;
            label2.Text = status;
        }

        public void UpdateCoordinates(string coordinates)
        {
            label1.Text = coordinates;
        }
    }
}
