using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;


namespace yunus_emlak_3
{
    public partial class Giriş : Form
    {
        public Giriş()
        {
            InitializeComponent();
        }
        SqlConnection bağlanti = new SqlConnection(@"Data Source=DESKTOP-KIOVS2P\SQLEXPRESS;Initial Catalog=GİRİŞ;Integrated Security=True");


        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        bool move;
        int mouse_x;
        int mouse_y;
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_Enter(object sender, EventArgs e)
        {

            if (textBox1.Text == "Kullanıcı Adı")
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

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            kayıtol form1 = new kayıtol();
            form1.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bağlanti.Open();
            SqlCommand komut=new SqlCommand("select * from kayıtol where kul_adı='" + textBox1.Text+"'and şifre='"+textBox2.Text+"'",bağlanti);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                panel form1 = new panel();
                form1.Show();
                this.Hide();
                textBox1.Clear();
                textBox2.Clear();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya Şifre yanlış");
                textBox1.Clear();
                textBox2.Clear();
            }
            bağlanti.Close();
           
        }
    }
}
