using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa138_Validated
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                if(Convert.ToInt16(textBox2.Text)<0 || Convert.ToInt16(textBox2.Text) > 100)
                {
                    MessageBox.Show("Sınav notu 0-100 arasında olmalıdır.");
                    e.Cancel = true;
                    textBox2.Text = "";
                }
            }
            catch
            {
                textBox2.Text = "Sınav notu geçersizdir.";
                e.Cancel = true;
            }
        }

        int yer_at_isaretci, yer_nokta_isareti;

        private void textBox3_Validating(object sender, CancelEventArgs e)
        {
            // Mail adresinde mutlaka @ ve . işaretleri bulunmalıdır.
            // ikinci harften itibaren @ işaretinin aranması yapılıyor.
            yer_at_isaretci = textBox3.Text.IndexOf("@", 1);

            // @ işaretçisinden sonra . işareti aranıyor.
            if (yer_at_isaretci > 0)
            {
                yer_nokta_isareti = textBox3.Text.IndexOf(".", yer_at_isaretci + 1);
            }

            // @ işaretçi veya . işareti yoksa veya . sondaysa
            if(yer_at_isaretci < 0 || yer_nokta_isareti < 0 || yer_nokta_isareti == textBox3.Text.Length - 1)
            {
                MessageBox.Show("Mail adresi yanlış girlmiştir.");
                e.Cancel = true;
            }
        }

        int yer_ilk_bosluk_bul, yer_ikinci_bosluk_bul;

        private void textBox5_Validating(object sender, CancelEventArgs e)
        {
            // uzunluk 10 değilse
            if(textBox5.Text.Length != 10)
            {
                MessageBox.Show("Telefon *** *** **** şeklinde olmalıdır.");
                e.Cancel = true;
            }
        }

        private void textBox4_Validating(object sender, CancelEventArgs e)
        {
            // ilk boşluğu bul
            yer_ilk_bosluk_bul = textBox4.Text.IndexOf(" ");

            // ikinci boşluğu bul
            if (yer_ilk_bosluk_bul >= 0)
            {
                yer_ikinci_bosluk_bul = textBox4.Text.IndexOf(" ", yer_ilk_bosluk_bul + 1);
            }

            //uzunluk 9 değilse veya 2 tane boşluk bırakılmadıysa veya boşluklardan biri sondaysa
            if(textBox4.Text.Length != 9 || yer_ilk_bosluk_bul <0 || yer_ikinci_bosluk_bul<0 ||yer_ikinci_bosluk_bul == textBox4.Text.Length - 1)
            {
                MessageBox.Show("Plaka 34 KOZ 5552 şeklinde olmalıdır.");
                e.Cancel = true;
            }
        }



    }
}
