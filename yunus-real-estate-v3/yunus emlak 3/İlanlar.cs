using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace yunus_emlak_3
{
    public partial class İlanlar : Form
    {
        public İlanlar()
        {
            InitializeComponent();
            LoadTheme();
        }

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
            label1.ForeColor=ThemeColor.PinaryColor;
        }

            private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "SEARCH")
            {
                textBox1.Text="";
                textBox1.ForeColor=Color.Black;

            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text=="")
            {
                textBox1.Text="SEARCH";
                textBox1.ForeColor= Color.Silver;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void İlanlar_Load(object sender, EventArgs e)
        {

        }
    }
}
