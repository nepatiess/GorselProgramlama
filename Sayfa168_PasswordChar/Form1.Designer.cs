namespace Sayfa168_PasswordChar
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.Btn_tamam = new System.Windows.Forms.Button();
            this.Btn_iptal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(64, 67);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(210, 24);
            this.textBox1.TabIndex = 0;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Btn_tamam
            // 
            this.Btn_tamam.Location = new System.Drawing.Point(24, 155);
            this.Btn_tamam.Name = "Btn_tamam";
            this.Btn_tamam.Size = new System.Drawing.Size(149, 23);
            this.Btn_tamam.TabIndex = 1;
            this.Btn_tamam.Text = "Tamam";
            this.Btn_tamam.UseVisualStyleBackColor = true;
            this.Btn_tamam.Click += new System.EventHandler(this.Btn_tamam_Click);
            // 
            // Btn_iptal
            // 
            this.Btn_iptal.Location = new System.Drawing.Point(179, 155);
            this.Btn_iptal.Name = "Btn_iptal";
            this.Btn_iptal.Size = new System.Drawing.Size(149, 23);
            this.Btn_iptal.TabIndex = 2;
            this.Btn_iptal.Text = "İptal";
            this.Btn_iptal.UseVisualStyleBackColor = true;
            this.Btn_iptal.Click += new System.EventHandler(this.Btn_iptal_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(347, 270);
            this.Controls.Add(this.Btn_iptal);
            this.Controls.Add(this.Btn_tamam);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button Btn_tamam;
        private System.Windows.Forms.Button Btn_iptal;
    }
}

