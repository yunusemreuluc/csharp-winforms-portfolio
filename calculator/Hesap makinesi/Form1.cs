using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hesap_makinesi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double sayı1;
            double  sayı2;
            double sonuc;

            sayı1 = Convert.ToDouble(textBox1.Text);
            sayı2 = Convert.ToDouble(textBox2.Text);

            sonuc =sayı1+sayı2;
            label4.Text=sonuc.ToString();
          
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double a, b, sonuc;
            a = Convert.ToDouble(textBox4.Text);
            b = Convert.ToDouble(textBox3.Text);
            sonuc =a*b;
            label5.Text =sonuc.ToString();
        }
    }
}
