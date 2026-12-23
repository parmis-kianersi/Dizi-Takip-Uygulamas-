namespace dizi_takip_projesi
{
    partial class SezonBolumYonetimi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblSezon = new Label();
            lblBolum = new Label();
            lblSure = new Label();
            cmbSezon = new ComboBox();
            txtSure = new TextBox();
            txtBolumSayisi = new TextBox();
            btnBolumSil = new Button();
            btnBolumEkle = new Button();
            lstBolumler = new CheckedListBox();
            btnSezonEkle = new Button();
            btnIzlendi = new Button();
            btnSezonSil = new Button();
            SuspendLayout();
            // 
            // lblSezon
            // 
            lblSezon.AutoSize = true;
            lblSezon.BackColor = SystemColors.ActiveCaption;
            lblSezon.Location = new Point(53, 48);
            lblSezon.Name = "lblSezon";
            lblSezon.Size = new Size(38, 15);
            lblSezon.TabIndex = 0;
            lblSezon.Text = "Sezon";
            // 
            // lblBolum
            // 
            lblBolum.AutoSize = true;
            lblBolum.BackColor = SystemColors.ActiveCaption;
            lblBolum.Location = new Point(40, 88);
            lblBolum.Name = "lblBolum";
            lblBolum.Size = new Size(74, 15);
            lblBolum.TabIndex = 1;
            lblBolum.Text = "Bölüm Sayısı";
            // 
            // lblSure
            // 
            lblSure.AutoSize = true;
            lblSure.BackColor = SystemColors.ActiveCaption;
            lblSure.Location = new Point(52, 124);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(51, 15);
            lblSure.TabIndex = 2;
            lblSure.Text = "Süre(dk)";
            // 
            // cmbSezon
            // 
            cmbSezon.FormattingEnabled = true;
            cmbSezon.Location = new Point(125, 45);
            cmbSezon.Name = "cmbSezon";
            cmbSezon.Size = new Size(121, 23);
            cmbSezon.TabIndex = 3;
            cmbSezon.SelectedIndexChanged += cmbSezon_SelectedIndexChanged;
            // 
            // txtSure
            // 
            txtSure.Location = new Point(125, 121);
            txtSure.Name = "txtSure";
            txtSure.Size = new Size(100, 23);
            txtSure.TabIndex = 4;
            // 
            // txtBolumSayisi
            // 
            txtBolumSayisi.Location = new Point(125, 80);
            txtBolumSayisi.Name = "txtBolumSayisi";
            txtBolumSayisi.Size = new Size(100, 23);
            txtBolumSayisi.TabIndex = 5;
            // 
            // btnBolumSil
            // 
            btnBolumSil.BackColor = SystemColors.ActiveCaption;
            btnBolumSil.Location = new Point(40, 193);
            btnBolumSil.Name = "btnBolumSil";
            btnBolumSil.Size = new Size(104, 23);
            btnBolumSil.TabIndex = 6;
            btnBolumSil.Text = "Bölümleri Sil";
            btnBolumSil.UseVisualStyleBackColor = false;
            btnBolumSil.Click += btnBolumSil_Click;
            // 
            // btnBolumEkle
            // 
            btnBolumEkle.BackColor = SystemColors.ActiveCaption;
            btnBolumEkle.Location = new Point(40, 166);
            btnBolumEkle.Name = "btnBolumEkle";
            btnBolumEkle.Size = new Size(104, 23);
            btnBolumEkle.TabIndex = 7;
            btnBolumEkle.Text = "Bölümleri Ekle";
            btnBolumEkle.UseVisualStyleBackColor = false;
            btnBolumEkle.Click += btnBolumEkle_Click;
            // 
            // lstBolumler
            // 
            lstBolumler.FormattingEnabled = true;
            lstBolumler.Location = new Point(304, 45);
            lstBolumler.Name = "lstBolumler";
            lstBolumler.Size = new Size(219, 130);
            lstBolumler.TabIndex = 8;
            // 
            // btnSezonEkle
            // 
            btnSezonEkle.BackColor = SystemColors.ActiveCaption;
            btnSezonEkle.Location = new Point(171, 164);
            btnSezonEkle.Name = "btnSezonEkle";
            btnSezonEkle.Size = new Size(75, 23);
            btnSezonEkle.TabIndex = 9;
            btnSezonEkle.Text = "Sezon Ekle";
            btnSezonEkle.UseVisualStyleBackColor = false;
            btnSezonEkle.Click += btnSezonEkle_Click;
            // 
            // btnIzlendi
            // 
            btnIzlendi.BackColor = SystemColors.ActiveCaption;
            btnIzlendi.Location = new Point(108, 232);
            btnIzlendi.Name = "btnIzlendi";
            btnIzlendi.Size = new Size(75, 23);
            btnIzlendi.TabIndex = 10;
            btnIzlendi.Text = "İzlendi ✓";
            btnIzlendi.UseVisualStyleBackColor = false;
            btnIzlendi.Click += btnIzlendi_Click;
            // 
            // btnSezonSil
            // 
            btnSezonSil.BackColor = SystemColors.ActiveCaption;
            btnSezonSil.Location = new Point(171, 193);
            btnSezonSil.Name = "btnSezonSil";
            btnSezonSil.Size = new Size(75, 23);
            btnSezonSil.TabIndex = 11;
            btnSezonSil.Text = "Sezon Sil";
            btnSezonSil.UseVisualStyleBackColor = false;
            btnSezonSil.Click += btnSezonSil_Click;
            // 
            // SezonBolumYonetimi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(535, 275);
            Controls.Add(btnSezonSil);
            Controls.Add(btnIzlendi);
            Controls.Add(btnSezonEkle);
            Controls.Add(lstBolumler);
            Controls.Add(btnBolumEkle);
            Controls.Add(btnBolumSil);
            Controls.Add(txtBolumSayisi);
            Controls.Add(txtSure);
            Controls.Add(cmbSezon);
            Controls.Add(lblSure);
            Controls.Add(lblBolum);
            Controls.Add(lblSezon);
            Name = "SezonBolumYonetimi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SezonBolumYonetimi";
            Load += SezonBolumYonetimi_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSezon;
        private Label lblBolum;
        private Label lblSure;
        private ComboBox cmbSezon;
        private TextBox txtSure;
        private TextBox txtBolumSayisi;
        private Button btnBolumSil;
        private Button btnBolumEkle;
        private CheckedListBox lstBolumler;
        private Button btnSezonEkle;
        private Button btnIzlendi;
        private Button btnSezonSil;
    }
}