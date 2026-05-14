using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RamdomLig
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        Random random = new Random();
        int fb = 0;
        int gs = 0;
        int bjk = 0;
        int ts = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            int a = random.Next(0, 6);
            int b = random.Next(0, 6);
            int c = random.Next(0, 6);
            int d = random.Next(0, 6);

            label4.Text=a.ToString();
            label5.Text=b.ToString();
            label6.Text=c.ToString();
            label7.Text=d.ToString();

            if (Convert.ToInt32(label4.Text)>Convert.ToInt32(label5.Text))
            {
                gs=gs+3;
                label12.Text=gs.ToString();
            }
            if (Convert.ToInt32(label5.Text)>Convert.ToInt32(label4.Text))
            {
                fb=fb+3;
                label14.Text=fb.ToString();
            }
            if (Convert.ToInt32(label4.Text)==Convert.ToInt32(label5.Text))
            {
                gs=gs+1;
                fb=fb+1;
                label12.Text=gs.ToString();
                label14.Text=fb.ToString();
            }
            if (Convert.ToInt32(label6.Text)>Convert.ToInt32(label7.Text))
            {
                bjk=bjk+3;
                label11.Text=bjk.ToString();
            }
            if (Convert.ToInt32(label7.Text)>Convert.ToInt32(label6.Text))
            {
                ts=ts+3;
                label13.Text=ts.ToString();
            }
            if (Convert.ToInt32(label7.Text)==Convert.ToInt32(label6.Text))
            {
                bjk=bjk+1;
                ts=ts+1;
                label11.Text=bjk.ToString();
                label13.Text=ts.ToString();
            }
        }
        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            int a = random.Next(0, 6);
            int b = random.Next(0, 6);
            int c = random.Next(0, 6);
            int d = random.Next(0, 6);

            label17.Text=a.ToString();
            label22.Text=b.ToString();
            label15.Text=c.ToString();
            label21.Text=d.ToString();

            if (Convert.ToInt32(label17.Text)>Convert.ToInt32(label22.Text))
            {
                gs=gs+3;
                label12.Text=gs.ToString();
            }
            if (Convert.ToInt32(label22.Text)>Convert.ToInt32(label17.Text))
            {
                bjk=bjk+3;
                label11.Text=bjk.ToString();
            }
            if (Convert.ToInt32(label22.Text)==Convert.ToInt32(label17.Text))
            {
                gs=gs+1;
                bjk=bjk+1;
                label12.Text=gs.ToString();
                label11.Text=bjk.ToString();
            }
            if (Convert.ToInt32(label15.Text)>Convert.ToInt32(label21.Text))
            {
                fb=fb+3;
                label14.Text=fb.ToString();
            }
            if (Convert.ToInt32(label21.Text)>Convert.ToInt32(label15.Text))
            {
                ts=ts+3;
                label13.Text=ts.ToString();
            }
            if (Convert.ToInt32(label21.Text)==Convert.ToInt32(label15.Text))
            {
                fb=fb+1;
                ts=ts+1;
                label14.Text=fb.ToString();
                label13.Text=ts.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button3.Enabled = false;
            button4.Visible= true;
            int a = random.Next(0, 6);
            int b = random.Next(0, 6);
            int c = random.Next(0, 6);
            int d = random.Next(0, 6);

            label29.Text=a.ToString();
            label30.Text=b.ToString();
            label31.Text=c.ToString();
            label32.Text=d.ToString();

            if (Convert.ToInt32(label29.Text)>Convert.ToInt32(label30.Text))
            {
                gs=gs+3;
                label12.Text=gs.ToString();
            }
            if (Convert.ToInt32(label30.Text)>Convert.ToInt32(label29.Text))
            {
                ts=ts+3;
                label13.Text=ts.ToString();
            }
            if (Convert.ToInt32(label29.Text)==Convert.ToInt32(label30.Text))
            {
                gs=gs+1;
                ts=ts+1;
                label12.Text=gs.ToString();
                label13.Text=ts.ToString();
            }
            if (Convert.ToInt32(label31.Text)>Convert.ToInt32(label32.Text))
            {
                bjk=bjk+3;
                label11.Text=bjk.ToString();
            }
            if (Convert.ToInt32(label32.Text)>Convert.ToInt32(label31.Text))
            {
                fb=fb+3;
                label14.Text=ts.ToString();
            }
            if (Convert.ToInt32(label32.Text)==Convert.ToInt32(label31.Text))
            {
                fb=fb+1;
                bjk=bjk+1;
                label14.Text=fb.ToString();
                label11.Text=bjk.ToString();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label39.Text="Şampiyon!!!!";

            if(Convert.ToInt32(label12.Text)>Convert.ToInt32(label11.Text) &&
                Convert.ToInt32(label12.Text)>Convert.ToInt32(label13.Text) &&
                Convert.ToInt32(label12.Text)>Convert.ToInt32(label14.Text))
            {
                axWindowsMediaPlayer1.URL="C:\\Users\\Yunus Uluç\\Desktop\\C# resimleri\\gs.mp3";
                pictureBox1.ImageLocation="C:\\Users\\Yunus Uluç\\Desktop\\C# resimleri\\gs.jpg";
            }
            if (Convert.ToInt32(label11.Text)>Convert.ToInt32(label12.Text) &&
                Convert.ToInt32(label11.Text)>Convert.ToInt32(label13.Text) &&
                Convert.ToInt32(label11.Text)>Convert.ToInt32(label14.Text))
            {
                axWindowsMediaPlayer1.URL="C:\\Users\\Yunus Uluç\\Desktop\\C# resimleri\\bjk.mp3";
                pictureBox1.ImageLocation="C:\\Users\\Yunus Uluç\\Desktop\\C# resimleri\\bjk.dib";
            }
            if (Convert.ToInt32(label13.Text)>Convert.ToInt32(label11.Text) &&
                Convert.ToInt32(label13.Text)>Convert.ToInt32(label12.Text) &&
                Convert.ToInt32(label13.Text)>Convert.ToInt32(label14.Text))
            {
                axWindowsMediaPlayer1.URL="C:\\Users\\Yunus Uluç\\Desktop\\C# resimleri\\ts.mp3";
                pictureBox1.ImageLocation="C:\\Users\\Yunus Uluç\\Desktop\\C# resimleri\\ts.webp";
            }
            if (Convert.ToInt32(label14.Text)>Convert.ToInt32(label11.Text) &&
                Convert.ToInt32(label14.Text)>Convert.ToInt32(label13.Text) &&
                Convert.ToInt32(label14.Text)>Convert.ToInt32(label12.Text))
            {
                axWindowsMediaPlayer1.URL="C:\\Users\\Yunus Uluç\\Desktop\\C# resimleri\\fb.mp3";
                pictureBox1.ImageLocation="C:\\Users\\Yunus Uluç\\Desktop\\C# resimleri\\fb.webp";
            }


        }

        private void label39_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
