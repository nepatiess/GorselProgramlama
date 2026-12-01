using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa169_Modified
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "";
            //kayit.dat dosyasının içindeki bilgiler alınıyor.
            try
            {
                System.IO.TextReader dosya = System.IO.File.OpenText("C:\\kayit\\kayit.dat");
                string satir;
                // boş olan satıra kadar
                while ((satir = dosya.ReadLine()) != null)
                {
                    textBox1.Text += satir + (char)13 + (char)10;
                }
                dosya.Close();
            }
            catch
            {

            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(textBox1.Modified == true) //bilgi değiştirildiyse
            {
                DialogResult c;
                c = MessageBox.Show("Değişiklikler kaydedilsin mi?", "Çıkış",
                    MessageBoxButtons.YesNo);
                if (c == DialogResult.Yes)
                {
                    // textBox kontrolü içindeki bilgileri kayit.dat içine yaz.
                    System.IO.TextWriter dosya = System.IO.File.CreateText("C:\\kayit\\kayit.dat");
                    dosya.Write(textBox1.Text);
                    dosya.Close();
                }
            }
        }
    }
}
