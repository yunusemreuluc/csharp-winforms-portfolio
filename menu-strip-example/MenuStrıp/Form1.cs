using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MenuStrıp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }

        private void çakallarlaDansToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Text="sadaslkdmalskmdaslkmdaşskmdşaslödşalsödşalsödiaödsiaödasidöasdölaisdöasdöasdöaşsdöaşsdöaşsödşasödalsödşal";
            listBox1.Items.Add("Çakallarla Dans");
            listBox2.Items.Add(toolStripComboBox1.Text);

        }
    }
}
