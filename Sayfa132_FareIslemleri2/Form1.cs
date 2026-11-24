using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa132_FareIslemleri2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_MouseEnter(object sender, EventArgs e)
        {
            //mouseun bulunduğu kontrole git
            (sender as Control).BackColor = Color.Green;
        }

        private void textBox1_MouseLeave(object sender, EventArgs e)
        {
            //mouseun bulunduğu kontrole git
            (sender as Control).BackColor = Color.White;
        }

        private void textBox1_MouseHover(object sender, EventArgs e)
        {
            //mouseun bulunduğu kontrole git
            (sender as Control).BackColor = Color.Yellow;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //olayları birleştir
            textBox2.MouseEnter += new EventHandler(textBox1_MouseEnter);
            textBox3.MouseEnter += new EventHandler(textBox1_MouseEnter);

            textBox2.MouseLeave += new EventHandler(textBox1_MouseLeave);
            textBox3.MouseLeave += new EventHandler(textBox1_MouseLeave);

            textBox2.MouseHover += new EventHandler(textBox1_MouseHover);
            textBox3.MouseHover += new EventHandler(textBox1_MouseHover);

        }

        private void textBox1_MouseMove(object sender, MouseEventArgs e)
        {
            // farenin textBox kontrolü içindeki koordinat değerleri
            textBox4.Text = e.X.ToString() + ", " + e.Y.ToString();
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            //textBox1 kontrolünün form içindeki fareyi takip etmesi sağlanır.
            textBox4.Left = e.X;
            textBox4.Top = e.Y;

            // farenin form içindeki koordinat değerleri
            this.Text = e.X.ToString() + ", " + e.Y.ToString();
        }
    }
}
