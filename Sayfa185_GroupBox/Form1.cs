using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa185_GroupBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int yas;
        private void Form1_Load(object sender, EventArgs e)
        {
            // Program açıldığında askerlik bilgilerini gizle.
            groupBox1.Visible = false;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

            // Bayan seçiliyse askerlik bilgilerini gizle.
            if (radioButton1.Checked == true)
            {
                groupBox1.Visible = false;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

            // Yaş bilgisini sayıya dönüştür.
            if (int.TryParse(textBox2.Text, out yas))
            {
                // Bay seçiliyse ve yaş 30'dan küçükse göster.
                if (radioButton2.Checked == true && yas < 30)
                {
                    groupBox1.Visible = true;
                }
                else
                {
                    groupBox1.Visible = false;
                }
            }
            else
            {
                groupBox1.Visible = false;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // Yaş değiştiğinde koşulları tekrar kontrol et.
            radioButton1_CheckedChanged(sender, e);
        }
    }
}
