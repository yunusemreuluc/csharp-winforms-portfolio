using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormlarArasıGeçiş
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "ninja" && textBox2.Text=="01234")
            {
                Form2 form2 = new Form2();
                form2.Show();
                this.Hide();
                
            }
            else
            {
                MessageBox.Show("Hatalı Giriş Yaptınız!!!");
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
