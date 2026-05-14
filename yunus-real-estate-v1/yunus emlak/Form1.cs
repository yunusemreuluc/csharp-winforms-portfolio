using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace yunus_emlak
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        bool move;
        int mouse_x;
        int mouse_y;
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mouse_x = e.X; mouse_y = e.Y;
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            move=false;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            { 
                this.SetDesktopLocation(MousePosition.X-mouse_x, MousePosition.Y-mouse_y);
            
            }


        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if(textBox1.Text == "Kullanıcı Adı")
            {
                textBox1.Text="";
                textBox1.ForeColor=Color.Black;

            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text=="")
            {
                textBox1.Text="Kullanıcı Adı";
                textBox1.ForeColor= Color.Silver;
            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text=="Şifre")
            {
                textBox2.Text="";
                textBox2.ForeColor= Color.Black;
                textBox2.PasswordChar= '*';
            }
        }
        char? boş = null;
        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (textBox2.Text=="")
            {
                textBox2.Text="Şifre";
                textBox2.ForeColor = Color.Silver;
                textBox2.PasswordChar=Convert.ToChar(boş);
            }
        }
    }
}
