namespace dizi_takip_projesi
{
    partial class FrmAnaSayfa
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            btnFavoriler = new Button();
            btnIzlemeListem = new Button();
            btnDizilerim = new Button();
            btnAnaSayfa = new Button();
            lblLogo = new Label();
            pnlIcerik = new Panel();
            lblDiziDetay = new Label();
            btnDiziSil = new Button();
            btnFavori = new Button();
            btnDiziEkle = new Button();
            cmbIzlemeDurumu = new ComboBox();
            lblBaslik = new Label();
            lblDurum = new Label();
            lblAciklama = new Label();
            lstDiziler = new ListBox();
            btnSezonBolum = new Button();
            pnlMenu.SuspendLayout();
            pnlIcerik.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = SystemColors.GradientActiveCaption;
            pnlMenu.Controls.Add(btnFavoriler);
            pnlMenu.Controls.Add(btnIzlemeListem);
            pnlMenu.Controls.Add(btnDizilerim);
            pnlMenu.Controls.Add(btnAnaSayfa);
            pnlMenu.Controls.Add(lblLogo);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Margin = new Padding(2, 1, 2, 1);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(124, 318);
            pnlMenu.TabIndex = 0;
            // 
            // btnFavoriler
            // 
            btnFavoriler.Location = new Point(14, 198);
            btnFavoriler.Margin = new Padding(2, 1, 2, 1);
            btnFavoriler.Name = "btnFavoriler";
            btnFavoriler.Size = new Size(81, 22);
            btnFavoriler.TabIndex = 4;
            btnFavoriler.Text = "Favoriler";
            btnFavoriler.UseVisualStyleBackColor = true;
            btnFavoriler.Click += btnFavoriler_Click;
            // 
            // btnIzlemeListem
            // 
            btnIzlemeListem.Location = new Point(14, 134);
            btnIzlemeListem.Margin = new Padding(2, 1, 2, 1);
            btnIzlemeListem.Name = "btnIzlemeListem";
            btnIzlemeListem.Size = new Size(81, 42);
            btnIzlemeListem.TabIndex = 3;
            btnIzlemeListem.Text = "İzleme Listem";
            btnIzlemeListem.UseVisualStyleBackColor = true;
            btnIzlemeListem.Click += btnIzlemeListem_Click;
            // 
            // btnDizilerim
            // 
            btnDizilerim.Location = new Point(14, 94);
            btnDizilerim.Margin = new Padding(2, 1, 2, 1);
            btnDizilerim.Name = "btnDizilerim";
            btnDizilerim.Size = new Size(81, 22);
            btnDizilerim.TabIndex = 2;
            btnDizilerim.Text = "Dizilerim";
            btnDizilerim.UseVisualStyleBackColor = true;
            // 
            // btnAnaSayfa
            // 
            btnAnaSayfa.Location = new Point(14, 49);
            btnAnaSayfa.Margin = new Padding(2, 1, 2, 1);
            btnAnaSayfa.Name = "btnAnaSayfa";
            btnAnaSayfa.Size = new Size(81, 22);
            btnAnaSayfa.TabIndex = 1;
            btnAnaSayfa.Text = "Ana Sayfa";
            btnAnaSayfa.UseVisualStyleBackColor = true;
            btnAnaSayfa.Click += btnAnaSayfa_Click;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = SystemColors.ButtonHighlight;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Margin = new Padding(2, 0, 2, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(87, 19);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "DiziTakip";
            // 
            // pnlIcerik
            // 
            pnlIcerik.BackColor = SystemColors.ButtonHighlight;
            pnlIcerik.Controls.Add(lblDiziDetay);
            pnlIcerik.Location = new Point(291, 49);
            pnlIcerik.Margin = new Padding(2, 1, 2, 1);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Size = new Size(166, 166);
            pnlIcerik.TabIndex = 5;
            // 
            // lblDiziDetay
            // 
            lblDiziDetay.Location = new Point(0, 0);
            lblDiziDetay.Name = "lblDiziDetay";
            lblDiziDetay.Size = new Size(154, 151);
            lblDiziDetay.TabIndex = 0;
            lblDiziDetay.Text = "Seçtiğin dizinin detaylarını görebilirsin";
            // 
            // btnDiziSil
            // 
            btnDiziSil.Location = new Point(146, 161);
            btnDiziSil.Name = "btnDiziSil";
            btnDiziSil.Size = new Size(85, 23);
            btnDiziSil.TabIndex = 7;
            btnDiziSil.Text = "Diziyi Sil";
            btnDiziSil.UseVisualStyleBackColor = true;
            btnDiziSil.Click += btnDiziSil_Click;
            // 
            // btnFavori
            // 
            btnFavori.Location = new Point(143, 104);
            btnFavori.Name = "btnFavori";
            btnFavori.Size = new Size(108, 22);
            btnFavori.TabIndex = 3;
            btnFavori.Text = "♡ Favorilere Ekle";
            btnFavori.UseVisualStyleBackColor = true;
            btnFavori.Click += btnFavori_Click;
            // 
            // btnDiziEkle
            // 
            btnDiziEkle.Location = new Point(145, 134);
            btnDiziEkle.Margin = new Padding(2, 1, 2, 1);
            btnDiziEkle.Name = "btnDiziEkle";
            btnDiziEkle.Size = new Size(86, 21);
            btnDiziEkle.TabIndex = 6;
            btnDiziEkle.Text = "+Yeni dizi ekle";
            btnDiziEkle.UseVisualStyleBackColor = true;
            btnDiziEkle.Click += btnDiziEkle_Click;
            // 
            // cmbIzlemeDurumu
            // 
            cmbIzlemeDurumu.BackColor = SystemColors.InactiveCaption;
            cmbIzlemeDurumu.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIzlemeDurumu.FormattingEnabled = true;
            cmbIzlemeDurumu.Location = new Point(143, 74);
            cmbIzlemeDurumu.Name = "cmbIzlemeDurumu";
            cmbIzlemeDurumu.Size = new Size(108, 23);
            cmbIzlemeDurumu.TabIndex = 1;
            cmbIzlemeDurumu.SelectedIndexChanged += cmbIzlemeDurumu_SelectedIndexChanged;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = SystemColors.GradientActiveCaption;
            lblBaslik.Location = new Point(143, 18);
            lblBaslik.Margin = new Padding(2, 0, 2, 0);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(68, 15);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Hoş Geldin!";
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.BackColor = SystemColors.ActiveCaption;
            lblDurum.ForeColor = SystemColors.ControlText;
            lblDurum.Location = new Point(143, 56);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(88, 15);
            lblDurum.TabIndex = 2;
            lblDurum.Text = "İzleme Durumu";
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Font = new Font("Sitka Text", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAciklama.Location = new Point(394, 14);
            lblAciklama.Margin = new Padding(2, 0, 2, 0);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(227, 19);
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "İzlediğin dizleri buradan takip et.";
            // 
            // lstDiziler
            // 
            lstDiziler.BackColor = SystemColors.ButtonShadow;
            lstDiziler.BorderStyle = BorderStyle.None;
            lstDiziler.ForeColor = SystemColors.Menu;
            lstDiziler.FormattingEnabled = true;
            lstDiziler.Location = new Point(461, 49);
            lstDiziler.Margin = new Padding(2, 1, 2, 1);
            lstDiziler.Name = "lstDiziler";
            lstDiziler.Size = new Size(129, 135);
            lstDiziler.TabIndex = 1;
            lstDiziler.SelectedIndexChanged += lstDiziler_SelectedIndexChanged;
            // 
            // btnSezonBolum
            // 
            btnSezonBolum.Location = new Point(146, 192);
            btnSezonBolum.Name = "btnSezonBolum";
            btnSezonBolum.Size = new Size(85, 46);
            btnSezonBolum.TabIndex = 1;
            btnSezonBolum.Text = "Sezon / Bölümler";
            btnSezonBolum.UseVisualStyleBackColor = true;
            btnSezonBolum.Click += btnSezonBolum_Click;
            // 
            // FrmAnaSayfa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(632, 318);
            Controls.Add(btnSezonBolum);
            Controls.Add(btnDiziSil);
            Controls.Add(lstDiziler);
            Controls.Add(btnDiziEkle);
            Controls.Add(btnFavori);
            Controls.Add(lblAciklama);
            Controls.Add(pnlIcerik);
            Controls.Add(cmbIzlemeDurumu);
            Controls.Add(pnlMenu);
            Controls.Add(lblDurum);
            Controls.Add(lblBaslik);
            Margin = new Padding(2, 1, 2, 1);
            Name = "FrmAnaSayfa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DiziTakip";
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlIcerik.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlMenu;
        private Button btnFavoriler;
        private Button btnIzlemeListem;
        private Button btnDizilerim;
        private Button btnAnaSayfa;
        private Label lblLogo;
        private Panel pnlIcerik;
        private Label lblBaslik;
        private Label lblAciklama;
        private Button btnDiziEkle;
        private ListBox lstDiziler;
        private ComboBox cmbIzlemeDurumu;
        private Label lblDurum;
        private Button btnFavori;
        private Button btnDiziSil;
        private Label lblDiziDetay;
        private Button btnSezonBolum;
    }
}
