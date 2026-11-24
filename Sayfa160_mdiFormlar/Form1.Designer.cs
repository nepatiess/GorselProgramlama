namespace Sayfa160_mdiFormlar
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dosyaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yeniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kapatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.görünümToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yatayDöşeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dikeyDöşeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.basamaklaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.simgeleriYerleştirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaToolStripMenuItem,
            this.görünümToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(927, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // dosyaToolStripMenuItem
            // 
            this.dosyaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yeniToolStripMenuItem,
            this.kapatToolStripMenuItem});
            this.dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
            this.dosyaToolStripMenuItem.Size = new System.Drawing.Size(51, 20);
            this.dosyaToolStripMenuItem.Text = "Dosya";
            // 
            // yeniToolStripMenuItem
            // 
            this.yeniToolStripMenuItem.Name = "yeniToolStripMenuItem";
            this.yeniToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.yeniToolStripMenuItem.Text = "Yeni";
            this.yeniToolStripMenuItem.Click += new System.EventHandler(this.yeniToolStripMenuItem_Click);
            // 
            // kapatToolStripMenuItem
            // 
            this.kapatToolStripMenuItem.Name = "kapatToolStripMenuItem";
            this.kapatToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.kapatToolStripMenuItem.Text = "Kapat";
            this.kapatToolStripMenuItem.Click += new System.EventHandler(this.kapatToolStripMenuItem_Click);
            // 
            // görünümToolStripMenuItem
            // 
            this.görünümToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yatayDöşeToolStripMenuItem,
            this.dikeyDöşeToolStripMenuItem,
            this.basamaklaToolStripMenuItem,
            this.simgeleriYerleştirToolStripMenuItem});
            this.görünümToolStripMenuItem.Name = "görünümToolStripMenuItem";
            this.görünümToolStripMenuItem.Size = new System.Drawing.Size(70, 20);
            this.görünümToolStripMenuItem.Text = "Görünüm";
            // 
            // yatayDöşeToolStripMenuItem
            // 
            this.yatayDöşeToolStripMenuItem.Name = "yatayDöşeToolStripMenuItem";
            this.yatayDöşeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.yatayDöşeToolStripMenuItem.Text = "Yatay Döşe";
            this.yatayDöşeToolStripMenuItem.Click += new System.EventHandler(this.yatayDöşeToolStripMenuItem_Click);
            // 
            // dikeyDöşeToolStripMenuItem
            // 
            this.dikeyDöşeToolStripMenuItem.Name = "dikeyDöşeToolStripMenuItem";
            this.dikeyDöşeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.dikeyDöşeToolStripMenuItem.Text = "Dikey Döşe";
            this.dikeyDöşeToolStripMenuItem.Click += new System.EventHandler(this.dikeyDöşeToolStripMenuItem_Click);
            // 
            // basamaklaToolStripMenuItem
            // 
            this.basamaklaToolStripMenuItem.Name = "basamaklaToolStripMenuItem";
            this.basamaklaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.basamaklaToolStripMenuItem.Text = "Basamakla";
            this.basamaklaToolStripMenuItem.Click += new System.EventHandler(this.basamaklaToolStripMenuItem_Click);
            // 
            // simgeleriYerleştirToolStripMenuItem
            // 
            this.simgeleriYerleştirToolStripMenuItem.Name = "simgeleriYerleştirToolStripMenuItem";
            this.simgeleriYerleştirToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.simgeleriYerleştirToolStripMenuItem.Text = "Simgeleri Yerleştir";
            this.simgeleriYerleştirToolStripMenuItem.Click += new System.EventHandler(this.simgeleriYerleştirToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(927, 585);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dosyaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yeniToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kapatToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem görünümToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yatayDöşeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dikeyDöşeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem basamaklaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem simgeleriYerleştirToolStripMenuItem;
    }
}

