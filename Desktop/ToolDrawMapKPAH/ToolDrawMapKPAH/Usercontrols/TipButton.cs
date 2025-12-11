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
    public partial class TipButton : Form
    {
        public TipButton()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.ShowInTaskbar = false;
        }

        public void ShowName(Point location)
        {
            this.Location = location;
            this.Show();
        }

        public void addText(string text)
        {
            label1.Text = text;
        }
    }
}
