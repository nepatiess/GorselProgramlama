using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa134_e.Button
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_MouseDown(object sender, MouseEventArgs e)
        {
            //farenin sol butonuna tıklandığında textBox kontrolündeki değer 1 artsın
            if(e.Button == MouseButtons.Left)
            {
                textBox1.Text = Convert.ToString(Convert.ToInt16(textBox1.Text) + 1);
            }

            //farenin sağ butonuna tıklandığında textBox kontrolündeki değer 1 azalsın
            if (e.Button == MouseButtons.Right)
            {
                textBox1.Text = Convert.ToString(Convert.ToInt16(textBox1.Text) - 1);
            }

            //farenin 4. butonuna tıklandığında textBox kontrolündeki değer 10 artsın
            if (e.Button == MouseButtons.XButton1)
            {
                textBox1.Text = Convert.ToString(Convert.ToInt16(textBox1.Text) + 10);
            }

            //farenin 5. butonuna tıklandığında textBox kontrolündeki değer 10 azalsın
            if (e.Button == MouseButtons.XButton2)
            {
                textBox1.Text = Convert.ToString(Convert.ToInt16(textBox1.Text) - 10);
            }
        }
    }
}
