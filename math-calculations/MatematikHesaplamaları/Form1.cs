using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatematikHesaplamaları
{
    public partial class Form1 : Form
    {
        private const bool V = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            double bırkenar;
            double alan,cevre;
            bırkenar=Convert.ToDouble(textBox1.Text);
            
           
            alan = bırkenar*bırkenar;
            cevre = 4*bırkenar;

            label5.Text=alan.ToString();
            label6.Text=cevre.ToString();


            
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label7.Visible=V;
            textBox2.Visible=V;
            label8.Visible=V;
            textBox3.Visible=V;
            label1.Text="KARE";
            button3.Visible=V;
            label2.Visible=true;
            textBox1.Visible=true;
            button4.Visible=true;
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            panel1.Visible=true;

        }



        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text="Dikdörtgen";
            label2.Visible=V;
            textBox1.Visible=V;
            button4.Visible=V;
            label7.Visible=true;
            textBox2.Visible=true;
            label8.Visible=true;
            textBox3.Visible=true;
            button3.Visible=true;
            


        }

        private void button3_Click(object sender, EventArgs e)
        {
            double uzunkenar,kısakenar;
            double dıkalan, dıkcevre;
            uzunkenar=Convert.ToDouble(textBox2.Text);
            kısakenar=Convert.ToDouble(textBox3.Text);

            dıkalan = uzunkenar*kısakenar;
            dıkcevre = (2*uzunkenar)+(2*kısakenar);

            label5.Text=dıkalan.ToString();
            label6.Text=dıkcevre.ToString();


        }
    }
}
 