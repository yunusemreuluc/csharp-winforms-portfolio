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
    public partial class kayıtol : Form
    {
        public kayıtol()
        {
            InitializeComponent();
        }
        SqlConnection bağlanti = new SqlConnection(@"Data Source=DESKTOP-KIOVS2P\SQLEXPRESS;Initial Catalog=GİRİŞ;Integrated Security=True");
        

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        bool move;
        int mouse_x;
        int mouse_y;
        private void kayıtol_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mouse_x = e.X; mouse_y = e.Y;
        }

        private void kayıtol_MouseUp(object sender, MouseEventArgs e)
        {
            move=false;
        }

        private void kayıtol_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X-mouse_x, MousePosition.Y-mouse_y);

            }
        }

        private void kayıtol_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sorgu = "insert into kayıtol(kul_adı,isim,soyad,şifre,telefon,eposta)values(@kul,@isim,@soyad,@şifre,@tel,@eposta)";
            SqlCommand komut = new SqlCommand(sorgu, bağlanti);
            komut.Parameters.AddWithValue("@kul", textBox3.Text);
            komut.Parameters.AddWithValue("@isim", textBox1.Text);
            komut.Parameters.AddWithValue("@soyad", textBox2.Text);
            komut.Parameters.AddWithValue("@şifre", textBox4.Text);
            komut.Parameters.AddWithValue("@tel", textBox5.Text);
            komut.Parameters.AddWithValue("@eposta", textBox6.Text);
            bağlanti.Open();
            komut.ExecuteNonQuery();
            MessageBox.Show("Kaydınız Başarılıyla Oluşturulmuşutur");
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            bağlanti.Close();
            Giriş form1 = new Giriş();
            form1.Show();
            this.Hide();

        }
    }
}
