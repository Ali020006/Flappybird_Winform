using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace flappysheep
{
    public partial class Form1 : Form
    {
        int gravity = 2;
        int sheepvelocity = 0;
        int skor = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (zamanlayici.Enabled == true)
                {
                    sheepvelocity = -20;
                }
                else
                {
                    zamanlayici.Enabled = true;
                    sheepvelocity = -15;
                    Mesaj.Visible = false;
                    sheepbox.Top = 275;
                    kiliç1.Top = 450; kiliç1.Left = 600;
                    kiliç2.Top = -150; kiliç2.Left = 600;
                    skor = 0;
                    kiliç1.Tag = "";
                    skorlb.Text = "Skor: " + 0;

                }
            }
        }

        private void zamanlayici_Tick(object sender, EventArgs e)
        {
            sheepvelocity += gravity;
            sheepbox.Top += sheepvelocity;
            if (sheepbox.Top + sheepbox.Height > this.ClientSize.Height)
            {
                sheepbox.Top = this.ClientSize.Height - sheepbox.Height;
                sheepvelocity = 0;
                zamanlayici.Enabled = false;
                Mesaj.Visible = true;
                Mesaj.Text = "(Kaybettin)Tekrar Başlamak İçin Space Tuşuna Bas";
            }
            if (sheepbox.Top < 0)
            {
                sheepvelocity = 0;
                zamanlayici.Enabled = false;
                Mesaj.Visible = true;
                Mesaj.Text = "(Kaybettin)Tekrar Başlamak İçin Space Tuşuna Bas";
            }

            kiliç1.Left -= 5;
            kiliç2.Left -= 5;
            if (kiliç2.Left < -100)
            {
                Random rnd = new Random();
                int offset = rnd.Next(-350, 0);
                kiliç1.Left = 600;
                kiliç2.Left= 600;
                kiliç2.Top = offset;
                kiliç1.Top = kiliç2.Top + kiliç2.Height + 200;
                kiliç1.Tag = "";
            }
            if (sheepbox.Bounds.IntersectsWith(kiliç1.Bounds) ||
                sheepbox.Bounds.IntersectsWith(kiliç2.Bounds))
            {
                sheepvelocity = 0;
                zamanlayici.Enabled = false;
                Mesaj.Visible = true;
                Mesaj.Text = "(Kaybettin)Tekrar Başlamak İçin Space Tuşuna Bas";
                
            }
            
            if (kiliç1.Left + kiliç1.Width < sheepbox.Left && !kiliç1.Tag.Equals("Scored"))   
            {
                skor++;
                skorlb.Text = "Skor: " + skor;
                kiliç1.Tag = "Scored";
            }


            
        }
    }
}
