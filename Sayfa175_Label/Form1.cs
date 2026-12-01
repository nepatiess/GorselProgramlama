using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayfa175_Label
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Belirtilen internet adresini açmak için.
            linkLabel1.Text = "Yahoo ana sayfasına gitmek için burayı tıklayınız";
            linkLabel1.Links.Add(32, 6, "https://www.yahoo.com");

            // Linkin normal rengi.
            linkLabel1.LinkColor = Color.Blue;

            // Ziyaret edilmiş linkin rengi.
            linkLabel1.VisitedLinkColor = Color.Red;

            // Linke basıldığı andaki renk.
            linkLabel1.ActiveLinkColor = Color.Brown;

            // Linkin altı her zaman çizili olsun.
            linkLabel1.LinkBehavior = LinkBehavior.AlwaysUnderline;

            // Mail göndermek için.
            linkLabel2.Text = "Mail göndermek için burayı tıklayınız";
            linkLabel2.Links.Add(20, 6, "mailto:zeynepkozz52@gmail.com");

            // Word programını çalıştırmak için.
            linkLabel3.Text = "Word programını çalıştırmak için burayı tıklayınız";
            linkLabel3.Links.Add(33, 6, "winword.exe");

            // Windows klasörünü açmak için.
            linkLabel4.Text = "Windows klasörünü açmak için burayı tıklayınız";
            linkLabel4.Links.Add(29, 6, @"C:\Windows");
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(e.Link.LinkData.ToString());
            e.Link.Visited = true;
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(e.Link.LinkData.ToString());

        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(e.Link.LinkData.ToString());

        }

        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(e.Link.LinkData.ToString());

        }
    }
}
