using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace At_Yarışı
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }
        int bırıncıatsoluzaklık, ıkıncıatsoluzaklık, ucuncuatsoluzaklık;
        Random g = new Random();
        private void timer1_Tick(object sender, EventArgs e)
        {

            int bırıncıatgenışlık = pictureBox1.Width;
            int ıkıncıatgenışlık = pictureBox2.Width;
            int ucuncuatgenışlık = pictureBox3.Width;

            int bıtısuzaklık = label5.Left;

            pictureBox1.Left += g.Next(3, 15);
            pictureBox2.Left+=g.Next(3, 15);
            pictureBox3.Left+=g.Next(3, 15);

            if(pictureBox1.Left>pictureBox2.Left+5 && pictureBox1.Left>pictureBox3.Left+5)
            {
                label6.Text="1 Numaralı At Liderliği Ele Geçirdi ";
            }
            if (pictureBox2.Left>pictureBox1.Left+5 && pictureBox2.Left>pictureBox3.Left+5)
            {
                label6.Text="2 Numaralı At Öne Geçti ";
            }
            if(pictureBox3.Left>pictureBox1.Left+5 && pictureBox3.Left>pictureBox2.Left+5)
            {
                label6.Text="3 Numaralı At İyi Bir Atakla Önde ";
            }
            

            
            if (bırıncıatgenışlık + pictureBox1.Left >= bıtısuzaklık)
            {
                timer1.Enabled = false;
                label6.Text=" "+ " "+ "1 Numaralı At Yarışı Kazandı!";
            }
            if (ıkıncıatgenışlık + pictureBox2.Left>=bıtısuzaklık)
            {
                timer1.Enabled=false;
                label6.Text=" "+ " "+ "2 Numaralı At Yarışı Kazandı!!";
            }
            if (ucuncuatgenışlık+pictureBox3.Left>=bıtısuzaklık)
            {
                timer1.Enabled=false;
                label6.Text=" "+ " "+ "3 Numaralı At Yarışı Kazandı!!!";
            }
            
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show("Çıkmak İstediğinizden Emin misiniz ?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (sonuc == DialogResult.No)
            {
                
                return;
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            bırıncıatsoluzaklık=pictureBox1.Left;
            ıkıncıatsoluzaklık = pictureBox2.Left;
            ucuncuatsoluzaklık=pictureBox3.Left;
            DialogResult sonuc = MessageBox.Show("Çıkmak İstediğinizden Emin misiniz ?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (sonuc == DialogResult.No)
            {

                return;
            }
            
            
        }

    }
}
