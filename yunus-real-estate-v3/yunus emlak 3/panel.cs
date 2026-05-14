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
    public partial class panel : Form
    {

        private Button currentButton;
        private Random random;
        private int tempIndex;
        private  object panelMenu;
        private Form activeForm;

        public panel()
        {
            InitializeComponent();
            random = new Random();
            
        }

        private Color SelectThemeColor()
        {
            int İndex = random.Next(ThemeColor.ColorList.Count);
            while (tempIndex == İndex)
            {
                İndex=random.Next(ThemeColor.ColorList.Count);
            }
            tempIndex= İndex;
            string color = ThemeColor.ColorList[İndex];
            return ColorTranslator.FromHtml(color);
        }
        private void ActivateButton(object btnSender)
        {
            if(btnSender != null)
            {
                   if(currentButton != (Button)btnSender)
                {
                    Disablebutton();
                    Color color = SelectThemeColor();
                    currentButton = (Button)btnSender;
                    currentButton.BackColor = color;
                    currentButton.ForeColor = Color.White;
                    currentButton.Font= new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
                    panel3.BackColor= color;
                    panel2.BackColor=ThemeColor.ChangeColorBrightness(color,-0.3);
                    ThemeColor.PinaryColor=color;
                    ThemeColor.SecondaryColor=ThemeColor.ChangeColorBrightness(color, -0.3);

                }
            }
        }

        private void Disablebutton()
        {
            foreach (Control previousBtn in panel1.Controls)
            {
                if(previousBtn.GetType()== typeof(Button))
                {
                    previousBtn.BackColor = Color.FromArgb(51, 51,76);
                    previousBtn.ForeColor = Color.White;
                    previousBtn.Font= new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
                }
            }
        }
        private void OpenChildFrom(Form childForm, object btnSender)
        {
            if(activeForm != null)
            {
                activeForm.Close();
            }
            ActivateButton(btnSender);
            activeForm=childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock= DockStyle.Fill;
            this.panel4.Controls.Add(childForm);
            this.panel4.Tag= childForm;
            childForm.BringToFront();
            childForm.Show();

        }
        private void panel_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            panel4.Controls.Clear();
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.TopLevel = false;
            panel4.Controls.Add(anaSayfa);
            anaSayfa.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            panel4.Controls.Clear();
            İlanlar ilanlar = new İlanlar();
            ilanlar.TopLevel = false;
            panel4.Controls.Add(ilanlar);
            ilanlar.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            panel4.Controls.Clear();
            İlamlarım ilanlarım=new İlamlarım();
            ilanlarım.TopLevel = false;
            panel4.Controls.Add(ilanlarım);
            ilanlarım.Show();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
