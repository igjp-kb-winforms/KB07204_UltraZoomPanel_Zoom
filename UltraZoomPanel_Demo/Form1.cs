using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UltraZoomPanel_Demo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ultraButton2_Click(object sender, EventArgs e)
        {
            this.ultraZoomPanel1.ZoomProperties.ZoomFactor = 1.5f;
        }

        private void ultraButton3_Click(object sender, EventArgs e)
        {
            this.ultraZoomPanel1.ZoomProperties.Reset();
        }
    }
}
