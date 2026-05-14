using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kronometre
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int dakıka=0;
        int sayıne=0;
        int saat=0;
        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled=true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int salıse=Convert.ToInt32(label4.Text);
            salıse++;
            label4.Text=salıse.ToString();
            if (salıse==100)
            {
                salıse = 0;
                label4.Text=salıse.ToString();
                sayıne++;
                label5.Text=sayıne.ToString();
                
            }
            if (sayıne==60)
            {
                sayıne = 0;
                label5.Text=sayıne.ToString();
                dakıka++;
                label6.Text=dakıka.ToString();
            }
            if (dakıka==60)
            {
                dakıka = 0;
                label6.Text=dakıka.ToString();
                saat++;
                label8.Text=saat.ToString();

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
