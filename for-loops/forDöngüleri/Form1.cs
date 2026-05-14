using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace forDöngüleri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int i=1;
        int toplam=0;
        int faktorıyel = 1;
        private void button1_Click(object sender, EventArgs e)
        {
            for (i = 0; i < 6; i++)
            {
                toplam=toplam+i;    
                listBox1.Items.Add(i);
                listBox2.Items.Add(toplam);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
           for(i = 1; i < 6; i++)
            {
                faktorıyel=faktorıyel*i;
                listBox3.Items.Add(faktorıyel);
                label3.Text=faktorıyel.ToString();

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
