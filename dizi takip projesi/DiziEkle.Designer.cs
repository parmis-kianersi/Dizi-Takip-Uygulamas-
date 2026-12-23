namespace dizi_takip_projesi
{
    partial class DiziEkle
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
            lblDiziAdi = new Label();
            lblTur = new Label();
            lblYil = new Label();
            lblSezon = new Label();
            lblBolum = new Label();
            txtSezon = new TextBox();
            txtYil = new TextBox();
            txtDiziAdi = new TextBox();
            txtBolum = new TextBox();
            cmbTur = new ComboBox();
            btnKaydet = new Button();
            btnIptal = new Button();
            SuspendLayout();
            // 
            // lblDiziAdi
            // 
            lblDiziAdi.AutoSize = true;
            lblDiziAdi.Location = new Point(15, 14);
            lblDiziAdi.Margin = new Padding(2, 0, 2, 0);
            lblDiziAdi.Name = "lblDiziAdi";
            lblDiziAdi.Size = new Size(47, 15);
            lblDiziAdi.TabIndex = 0;
            lblDiziAdi.Text = "Dizi Adı";
            // 
            // lblTur
            // 
            lblTur.AutoSize = true;
            lblTur.Location = new Point(15, 40);
            lblTur.Margin = new Padding(2, 0, 2, 0);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(24, 15);
            lblTur.TabIndex = 1;
            lblTur.Text = "Tür";
            // 
            // lblYil
            // 
            lblYil.AutoSize = true;
            lblYil.Location = new Point(15, 70);
            lblYil.Margin = new Padding(2, 0, 2, 0);
            lblYil.Name = "lblYil";
            lblYil.Size = new Size(54, 15);
            lblYil.TabIndex = 2;
            lblYil.Text = "Yayın Yılı";
            // 
            // lblSezon
            // 
            lblSezon.AutoSize = true;
            lblSezon.Location = new Point(15, 94);
            lblSezon.Margin = new Padding(2, 0, 2, 0);
            lblSezon.Name = "lblSezon";
            lblSezon.Size = new Size(70, 15);
            lblSezon.TabIndex = 3;
            lblSezon.Text = "Sezon Sayısı";
            // 
            // lblBolum
            // 
            lblBolum.AutoSize = true;
            lblBolum.Location = new Point(15, 116);
            lblBolum.Margin = new Padding(2, 0, 2, 0);
            lblBolum.Name = "lblBolum";
            lblBolum.Size = new Size(74, 15);
            lblBolum.TabIndex = 4;
            lblBolum.Text = "Bölüm Sayısı";
            // 
            // txtSezon
            // 
            txtSezon.Location = new Point(111, 86);
            txtSezon.Margin = new Padding(2, 1, 2, 1);
            txtSezon.Name = "txtSezon";
            txtSezon.Size = new Size(110, 23);
            txtSezon.TabIndex = 5;
            // 
            // txtYil
            // 
            txtYil.Location = new Point(112, 62);
            txtYil.Margin = new Padding(2, 1, 2, 1);
            txtYil.Name = "txtYil";
            txtYil.Size = new Size(110, 23);
            txtYil.TabIndex = 6;
            // 
            // txtDiziAdi
            // 
            txtDiziAdi.Location = new Point(112, 6);
            txtDiziAdi.Margin = new Padding(2, 1, 2, 1);
            txtDiziAdi.Name = "txtDiziAdi";
            txtDiziAdi.Size = new Size(110, 23);
            txtDiziAdi.TabIndex = 7;
            // 
            // txtBolum
            // 
            txtBolum.Location = new Point(111, 116);
            txtBolum.Margin = new Padding(2, 1, 2, 1);
            txtBolum.Name = "txtBolum";
            txtBolum.Size = new Size(110, 23);
            txtBolum.TabIndex = 8;
            // 
            // cmbTur
            // 
            cmbTur.FormattingEnabled = true;
            cmbTur.Location = new Point(111, 32);
            cmbTur.Margin = new Padding(2, 1, 2, 1);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(132, 23);
            cmbTur.TabIndex = 9;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(195, 150);
            btnKaydet.Margin = new Padding(2, 1, 2, 1);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(81, 22);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnIptal
            // 
            btnIptal.Location = new Point(111, 150);
            btnIptal.Margin = new Padding(2, 1, 2, 1);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(81, 22);
            btnIptal.TabIndex = 11;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = true;
            // 
            // DiziEkle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(282, 178);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Controls.Add(cmbTur);
            Controls.Add(txtBolum);
            Controls.Add(txtDiziAdi);
            Controls.Add(txtYil);
            Controls.Add(txtSezon);
            Controls.Add(lblBolum);
            Controls.Add(lblSezon);
            Controls.Add(lblYil);
            Controls.Add(lblTur);
            Controls.Add(lblDiziAdi);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2, 1, 2, 1);
            MaximizeBox = false;
            Name = "DiziEkle";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yeni dizi ekle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDiziAdi;
        private Label lblTur;
        private Label lblYil;
        private Label lblSezon;
        private Label lblBolum;
        private TextBox txtSezon;
        private TextBox txtYil;
        private TextBox txtDiziAdi;
        private TextBox txtBolum;
        private ComboBox cmbTur;
        private Button btnKaydet;
        private Button btnIptal;
    }
}