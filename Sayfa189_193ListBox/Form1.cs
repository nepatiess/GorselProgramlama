using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa189_193ListBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void sayi_guncelle()
        {
            label3.Text = "Listedeki eleman sayısı: " +
                          listBox1.Items.Count.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                listBox1.Items.Add(textBox1.Text);
                sayi_guncelle();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string[] gunler = {
                "Pazartesi", "Salı", "Çarşamba",
                "Perşembe", "Cuma", "Cumartesi", "Pazar"
        };

            listBox1.Items.AddRange(gunler);
            sayi_guncelle();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int no;

            if (int.TryParse(textBox2.Text, out no) &&
                no >= 0 && no <= listBox1.Items.Count)
            {
                listBox1.Items.Insert(no, textBox1.Text);
                sayi_guncelle();
            }
            else
            {
                MessageBox.Show("Geçersiz indis numarası.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int no;

            if (int.TryParse(textBox2.Text, out no) &&
                no >= 0 && no < listBox1.Items.Count)
            {
                listBox1.Items.RemoveAt(no);
                sayi_guncelle();
            }
            else
            {
                MessageBox.Show("Geçersiz indis numarası.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string eleman = textBox1.Text;

            if (listBox1.Items.Contains(eleman))
            {
                listBox1.Items.Remove(eleman);
                MessageBox.Show("Eleman silinmiştir.");
                sayi_guncelle();
            }
            else
            {
                MessageBox.Show("Eleman bulunamadı.");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                listBox1.Items.Remove(listBox1.SelectedItem);

                MessageBox.Show("Seçili eleman silinmiştir.");
                sayi_guncelle();
            }
            else
            {
                MessageBox.Show("Önce bir eleman seçiniz.");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            sayi_guncelle();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Listede " +
                listBox1.Items.Count +
                " tane eleman vardır.");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            int no;

            if (int.TryParse(textBox2.Text, out no) &&
                no >= 0 && no < listBox1.Items.Count)
            {
                MessageBox.Show(
                    listBox1.Items[no].ToString());
            }
            else
            {
                MessageBox.Show("Geçersiz indis numarası.");
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string aranan = textBox1.Text;

            int yer = listBox1.Items.IndexOf(aranan);

            if (yer == -1)
            {
                MessageBox.Show("Aradığınız kelime bulunamadı.");
            }
            else
            {
                MessageBox.Show("Aradığınız kelime " +
                    (yer + 1) + ". sıradadır.");

                listBox1.SelectedIndex = yer;
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string ekle = textBox1.Text;

            if (listBox1.Items.Contains(ekle) == true)
            {
                MessageBox.Show("Bu kelime zaten listede var.");
            }
            else
            {
                listBox1.Items.Add(ekle);

                MessageBox.Show(ekle +
                    " kelimesi listeye eklenmiştir.");

                sayi_guncelle();
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            string ekle = textBox1.Text;

            int yer = listBox1.FindString(ekle);

            if (yer > -1)
            {
                MessageBox.Show("Bu kelime ile başlayan eleman listede var.");

                listBox1.SelectedIndex = yer;
            }
            else
            {
                listBox1.Items.Add(ekle);

                MessageBox.Show(ekle +
                    " kelimesi listeye eklenmiştir.");

                sayi_guncelle();
            }
        }
    }
}
