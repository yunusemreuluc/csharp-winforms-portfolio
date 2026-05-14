using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace yunus_emlak_3
{
    public partial class İlamlarım : Form
    {
        public İlamlarım()
        {
            InitializeComponent();
            LoadTheme();
        }
        SqlConnection bağlanti = new SqlConnection(@"Data Source=DESKTOP-KIOVS2P\SQLEXPRESS;Initial Catalog=GİRİŞ;Integrated Security=True");
        private void LoadTheme()
        {
            foreach (Control btns in this.Controls)
            {
                if (btns.GetType()== typeof(Button))
                {
                    Button btn = (Button)btns;
                    btn.BackColor = ThemeColor.PinaryColor;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = ThemeColor.SecondaryColor;
                }
            }
            label1.ForeColor=ThemeColor.SecondaryColor;
            label2.ForeColor=ThemeColor.SecondaryColor;
            label3.ForeColor=ThemeColor.SecondaryColor;
            label4.ForeColor=ThemeColor.SecondaryColor;
            label5.ForeColor=ThemeColor.SecondaryColor;
            label6.ForeColor=ThemeColor.SecondaryColor;
            label7.ForeColor=ThemeColor.SecondaryColor;
            label8.ForeColor=ThemeColor.SecondaryColor;
            label9.ForeColor=ThemeColor.SecondaryColor;
            label10.ForeColor=ThemeColor.SecondaryColor;
            label11.ForeColor=ThemeColor.SecondaryColor;
            label12.ForeColor=ThemeColor.SecondaryColor;
            label13.ForeColor=ThemeColor.SecondaryColor;
            label14.ForeColor=ThemeColor.SecondaryColor;

        }
        private void İlamlarım_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();
            comboBox1.Text=String.Empty;
            comboBox2.Text=String.Empty;
            comboBox3.Text=String.Empty;
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            bağlanti.Open();
            string sorgu = "insert into ilanlarım(başlık,satıcı,telefon,eposta,şehir,oda,tür,metrekare,fiyat,adres,açıklama,kat,balkon,ısıtma)values(@baş,@sat,@tel,@eposta,@şehir,@oda,@tür,@metrekare,@fiyat,@adres,@açıklama,@kat,@balkon,@ısıtma)";
            SqlCommand komut = new SqlCommand(sorgu, bağlanti);
            komut.Parameters.AddWithValue("@baş", textBox8.Text);
            komut.Parameters.AddWithValue("@sat", textBox1.Text);
            komut.Parameters.AddWithValue("@tel", textBox2.Text);
            komut.Parameters.AddWithValue("@eposta", textBox3.Text);
            komut.Parameters.AddWithValue("@şehir", comboBox3.Text);
            komut.Parameters.AddWithValue("@oda", comboBox2.Text);
            komut.Parameters.AddWithValue("@tür", comboBox1.Text);
            komut.Parameters.AddWithValue("@metrekare", textBox4.Text);
            komut.Parameters.AddWithValue("@fiyat", textBox5.Text);
            komut.Parameters.AddWithValue("@adres", textBox7.Text);
            komut.Parameters.AddWithValue("@açıklama", textBox6.Text);
            komut.Parameters.AddWithValue("@kat", textBox10.Text);
            komut.Parameters.AddWithValue("@balkon", textBox11.Text);
            komut.Parameters.AddWithValue("@ısıtma", textBox9.Text);
            komut.ExecuteNonQuery();
           
            string başlık,Eposta,oda,şehir,satıcı, telefon,tür,metrekare,fiyat,adres,açıklama,ısıtma,balkon,kat,resim;
            satıcı=textBox1.Text;
            telefon=textBox2.Text;
            başlık=textBox8.Text;
            Eposta=textBox3.Text;
            oda=comboBox2.Text;
            şehir=comboBox3.Text;
            tür=comboBox1.Text;
            metrekare=textBox4.Text;
            fiyat=textBox5.Text;
            adres=textBox7.Text;
            açıklama=textBox6.Text;
            ısıtma=textBox9.Text;
            balkon=textBox11.Text;
            kat=textBox10.Text;
            resim=pictureBox1.ImageLocation;

            string[] bilgiler = { başlık, satıcı, telefon, Eposta, şehir, oda,  tür, metrekare, fiyat, adres, açıklama, kat , balkon,ısıtma,resim };
            ListViewItem kayıt = new ListViewItem(bilgiler);
            listView1.Items.Add(kayıt);
            MessageBox.Show("Kaydınız Başarılıyla Oluşturulmuşutur");
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
                     
            comboBox1.Text=String.Empty;
            comboBox2.Text=String.Empty;
            comboBox3.Text=String.Empty;
            bağlanti.Close();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            pictureBox1.ImageLocation=openFileDialog1.FileName;
            textBox12.Text=openFileDialog1.FileName;
        }
    }
}
