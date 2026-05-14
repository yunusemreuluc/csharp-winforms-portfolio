using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RadioButton_örneği
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int sayı = 50;
        int sayı2 = 5;
       
        int topla, çıkart, böl, çarp;

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            çarp=sayı*sayı2;
            label1.Text=çarp.ToString();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            çıkart=sayı-sayı2;
            label1.Text=çıkart.ToString();        
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            topla=sayı+sayı2;
            label1.Text=topla.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            böl=sayı/sayı2;
            label1.Text=böl.ToString();
        }
    }
}
