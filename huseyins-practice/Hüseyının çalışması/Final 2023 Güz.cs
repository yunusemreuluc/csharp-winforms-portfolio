using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hüseyının_çalışması
{
    public partial class form1 : Form
    {
        public form1()
        {
            InitializeComponent();
            for (int i = 0; i< 21; i++)
            {
                Lst_Sayı.Items.Add(i.ToString());
            }
            for (int i = 1; i<21; i++)
            {
                if (i%2==0)
                {
                    Lst_SayıC.Items.Add(i.ToString());
                }
                else{
                    Lst_SayıT.Items.Add(i.ToString());
                }
                     
            }
            
           
        }
      
        private void tanimla()
        {
            radioButton1.Enabled=false;
            radioButton2.Enabled=false;
            this.Text="Hüseyın";
        }
    
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void form1_Load(object sender, EventArgs e)
        {

        }

        private void Lst_Sayı_SelectedIndexChanged(object sender, EventArgs e)
        {
           

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
