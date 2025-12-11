using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ToolDrawMapKPAH.Usercontrols
{
    public partial class ContactPanel : UserControl
    {
        public ContactPanel()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            contacts("https://www.facebook.com/kattreogio");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            contacts("https://discord.gg/Xbd2p4rp");
        }

        private void contacts(string url)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            contacts("https://t.me/+CWQxtviVBDc5OWE9");
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            contacts("http://zaloapp.com/qr/p/in8jv4n37px3");
        }
    }
}
