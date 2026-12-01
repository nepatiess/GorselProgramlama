using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa168_PasswordChar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.PasswordChar = '*';

            // ESC düğmesine basıldıysa iptal düğmesi aktif olsun
            this.CancelButton = Btn_iptal;

            //ENTER düğmesine basıldıysa tamam düğmesi aktif olsun
            this.AcceptButton = Btn_tamam;
        }

        int hak = 0;
        private void Btn_tamam_Click(object sender, EventArgs e)
        {
            hak++;
            if(textBox1.Text == "1234") //Varsayılan şifre değeri
            {
                MessageBox.Show("Ana giriş menüsüne yönlendiriliyorsunuz.");
            }
            else
            {
                textBox1.Text = "";
                MessageBox.Show("Yanlış şifre girdiniz");

                if(hak == 3)
                {
                    this.DialogResult = DialogResult.Cancel;
                    MessageBox.Show("Şifreyi 3 defadan fazla girdiniz program kapatılacaktır");
                    this.Close();
                }
            }
        }

        private void Btn_iptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
