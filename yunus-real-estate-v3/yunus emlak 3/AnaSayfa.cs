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
    public partial class AnaSayfa : Form
    {
        public AnaSayfa()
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
            label1.ForeColor=ThemeColor.SecondaryColor;
            label2.ForeColor=ThemeColor.SecondaryColor;
        }

            private void AnaSayfa_Load(object sender, EventArgs e)
        {

        }
    }
}
