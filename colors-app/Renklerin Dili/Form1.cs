using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Renklerin_Dili
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin" && textBox2.Text == "12345")
            {
                Form2 g = new Form2();
                g.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Yanlış Girdin Gardaş!!");
                textBox1.Clear();
                textBox2.Clear();
            }
        }
  
       
    }
}
