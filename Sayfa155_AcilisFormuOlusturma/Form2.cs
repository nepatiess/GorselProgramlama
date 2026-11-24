using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa155_AcilisFormuOlusturma
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // açılış formu oluşturulur.
            Form1 baslangic_formu = new Form1();

            //form1 kapanana kadar bekler.
            baslangic_formu.ShowDialog();

            baslangic_formu.Dispose();
        }
    }
}
