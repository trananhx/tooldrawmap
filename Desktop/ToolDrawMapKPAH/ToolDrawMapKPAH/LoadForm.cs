using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ToolDrawMapKPAH
{
    public partial class LoadForm : Form
    {
        public LoadForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Opacity += 0.2;
            if (this.Opacity == 1)
            {
                Random random = new Random();
                int randomValue = random.Next(5, 20);

                panel2.Width += randomValue;
                if (panel2.Width >= 650)
                {
                    timer1.Stop();
                    this.Hide();
                }
            }
        }

        private void LoadForm_Load(object sender, EventArgs e)
        {
            this.Opacity = 0;
            timer1.Start();
        }
    }
}
