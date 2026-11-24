using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa147_ControlRemove
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int say, y = 30;

        // tıkla prosedürü
        private void tıkla(object sender, System.EventArgs e)
        {
            MessageBox.Show((sender as Button).Text + " tıklandı");
        }

        // Sil seçeneği tıklandığında aktif olan kontrol siliniyor
        private void silToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Controls.Remove(this.ActiveControl);
        }

        private void ekleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Button komut_dugmesi = new Button();
            komut_dugmesi.Top = y;
            komut_dugmesi.Left = 0;
            komut_dugmesi.Width = 150;
            say++;
            komut_dugmesi.Text = "Yeni komut düğmesi " + say.ToString();
            y += komut_dugmesi.Height + 5;

            // komut düğmesi tıklandığı zaman tıkla isimli prosedür çağrılarak prosedürün çalışması sağlanır.
            komut_dugmesi.Click += new EventHandler(tıkla);

            // button kontrolü forma ekleniyor
            this.Controls.Add(komut_dugmesi);
        }

       
    }
}
