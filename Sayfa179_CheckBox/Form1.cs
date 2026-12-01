using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa179_CheckBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double birim_fiyat = 0;
        double adet = 0;
        double ara_toplam = 0;
        double tutar = 0;

        // TextBox kontrollerinin TextChanged olayları
        private void islem_yap(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox2.Text, out birim_fiyat) ||
                !double.TryParse(textBox3.Text, out adet))
            {
                textBox4.Clear();
                return;
            }

            ara_toplam = birim_fiyat * adet;

            // Hem KDV hem bayi indirimi seçiliyse
            if (checkBox1.Checked == true &&
                checkBox2.Checked == true)
            {
                tutar = ara_toplam + ara_toplam * 0.18;
                tutar = tutar - tutar * 0.25;
            }

            // Sadece KDV seçiliyse
            else if (checkBox1.Checked == true &&
                     checkBox2.Checked == false)
            {
                tutar = ara_toplam + ara_toplam * 0.18;
            }

            // Sadece bayi indirimi seçiliyse
            else if (checkBox1.Checked == false &&
                     checkBox2.Checked == true)
            {
                tutar = ara_toplam - ara_toplam * 0.25;
            }

            // İkisi de seçili değilse
            else
            {
                tutar = ara_toplam;
            }

            textBox4.Text = tutar.ToString();
        }

        // CheckBox kontrollerinin CheckedChanged olayları
        private void ekle_indir(object sender, EventArgs e)
        {
            islem_yap(sender, e);
        }
    }

}
