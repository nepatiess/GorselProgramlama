using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa171_SeciliBolgeIleCalisma
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.HideSelection = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.SelectAll();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Seçili alan varsa seçili bölgeyi büyük harfe çevir
            if(textBox1.SelectionLength > 0)
            {
                textBox1.SelectedText = textBox1.SelectedText.ToUpper();
            }
            // seçili bölge yoksa tümünü büyük harfe çevir
            else
            {
                textBox1.Text = textBox1.Text.ToUpper();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string aranan_kelime = textBox1.Text;
            int yer;

            //Arama kutusu boşa işlem yapma
            if(aranan_kelime == "")
            {
                MessageBox.Show("Aranacak kelimeyi giriniz:");
                return;
            }

            // Seçili bölge varsa aramaya seçimin sonundan başla
            if(textBox1.SelectionLength > 0)
            {
                yer=textBox1.Text.IndexOf(
                    aranan_kelime,
                    textBox1.SelectionStart + 
                    textBox1.SelectionLength );
            }
            else
            {
                // Seçili bölge yoksa baştan ara
                yer = textBox1.Text.IndexOf(aranan_kelime); 
            }

            // Aranan kelime bulunamadıysa
            if(yer == -1)
            {
                MessageBox.Show("Aranan ifade bulunamadı");
            }
            else
            {
                // Bulunan kelimeyi seç
                textBox1.Select(yer, aranan_kelime.Length);

                // Seçilen kelimeyi görünür alana getir.
                textBox1.ScrollToCaret();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Seçilen bölge varsa seçili alan silinir
            if(textBox1.SelectionLength > 0)
            {
                textBox1.SelectedText = "";
            }

            // Seçili bölge yoksa tümü silinir
            else
            {
                textBox1.Text = "";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Seçili alan varsa seçili bölgeyi küçük harfe çevir
            if (textBox1.SelectionLength > 0)
            {
                textBox1.SelectedText = textBox1.SelectedText.ToLower();
            }
            // seçili bölge yoksa tümünü küçük harfe çevir
            else
            {
                textBox1.Text = textBox1.Text.ToLower();
            }
        }
    }
}
