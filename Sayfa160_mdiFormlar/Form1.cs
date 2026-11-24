using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa160_mdiFormlar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Form2 cocuk_form = new Form2();
            cocuk_form.MdiParent = this;
            cocuk_form.Show();
        }

        int yeni_form_sayisi = 0;
        private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            yeni_form_sayisi++;
            Form2 cocuk_form = new Form2();
            cocuk_form.MdiParent = this;
            cocuk_form.Text = "Yeni Form" + yeni_form_sayisi.ToString();
            cocuk_form.Show();
        }

        private void kapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(this.ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
        }

        private void yatayDöşeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void dikeyDöşeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void basamaklaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void simgeleriYerleştirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.ArrangeIcons);
        }
    }
}
