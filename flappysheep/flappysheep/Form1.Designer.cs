namespace flappysheep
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
            this.components = new System.ComponentModel.Container();
            this.sheepbox = new System.Windows.Forms.PictureBox();
            this.kiliç2 = new System.Windows.Forms.PictureBox();
            this.kiliç1 = new System.Windows.Forms.PictureBox();
            this.zamanlayici = new System.Windows.Forms.Timer(this.components);
            this.Mesaj = new System.Windows.Forms.Label();
            this.skorlb = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.sheepbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kiliç2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kiliç1)).BeginInit();
            this.SuspendLayout();
            // 
            // sheepbox
            // 
            this.sheepbox.BackColor = System.Drawing.Color.Transparent;
            this.sheepbox.Image = global::flappysheep.Properties.Resources.Goyun;
            this.sheepbox.Location = new System.Drawing.Point(100, 240);
            this.sheepbox.Name = "sheepbox";
            this.sheepbox.Size = new System.Drawing.Size(60, 60);
            this.sheepbox.TabIndex = 0;
            this.sheepbox.TabStop = false;
            // 
            // kiliç2
            // 
            this.kiliç2.BackColor = System.Drawing.Color.Transparent;
            this.kiliç2.Image = global::flappysheep.Properties.Resources.üstkılıç;
            this.kiliç2.Location = new System.Drawing.Point(600, -150);
            this.kiliç2.Name = "kiliç2";
            this.kiliç2.Size = new System.Drawing.Size(94, 400);
            this.kiliç2.TabIndex = 1;
            this.kiliç2.TabStop = false;
            // 
            // kiliç1
            // 
            this.kiliç1.BackColor = System.Drawing.Color.Transparent;
            this.kiliç1.Image = global::flappysheep.Properties.Resources.altkılıç1;
            this.kiliç1.Location = new System.Drawing.Point(600, 450);
            this.kiliç1.Name = "kiliç1";
            this.kiliç1.Size = new System.Drawing.Size(94, 400);
            this.kiliç1.TabIndex = 2;
            this.kiliç1.TabStop = false;
            // 
            // zamanlayici
            // 
            this.zamanlayici.Interval = 20;
            this.zamanlayici.Tick += new System.EventHandler(this.zamanlayici_Tick);
            // 
            // Mesaj
            // 
            this.Mesaj.BackColor = System.Drawing.Color.Transparent;
            this.Mesaj.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Mesaj.Location = new System.Drawing.Point(150, 130);
            this.Mesaj.Name = "Mesaj";
            this.Mesaj.Size = new System.Drawing.Size(300, 100);
            this.Mesaj.TabIndex = 3;
            this.Mesaj.Text = "Başlamak için Space tuşuna bas";
            this.Mesaj.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // skorlb
            // 
            this.skorlb.AutoSize = true;
            this.skorlb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.skorlb.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.skorlb.Location = new System.Drawing.Point(2, 9);
            this.skorlb.Name = "skorlb";
            this.skorlb.Size = new System.Drawing.Size(92, 29);
            this.skorlb.TabIndex = 4;
            this.skorlb.Text = "SKOR:";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(582, 653);
            this.Controls.Add(this.skorlb);
            this.Controls.Add(this.Mesaj);
            this.Controls.Add(this.kiliç1);
            this.Controls.Add(this.kiliç2);
            this.Controls.Add(this.sheepbox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "flappyform";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.sheepbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kiliç2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kiliç1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox sheepbox;
        private System.Windows.Forms.PictureBox kiliç2;
        private System.Windows.Forms.PictureBox kiliç1;
        private System.Windows.Forms.Timer zamanlayici;
        private System.Windows.Forms.Label Mesaj;
        private System.Windows.Forms.Label skorlb;
    }
}

