using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using dizi_takip_projesi;
using dizi_takip_projesi.Models;

namespace dizi_takip_projesi
{

    public partial class SezonBolumYonetimi : Form
    {
        private Dizi secilenDizi;
        public SezonBolumYonetimi(Dizi dizi)
        {
            InitializeComponent();

            secilenDizi = dizi;

            foreach (Sezon sezon in secilenDizi.Sezonlar)
            {
                cmbSezon.Items.Add("Sezon " + sezon.SezonNo);
            }
        }

        private void btnSezonEkle_Click(object sender, EventArgs e)
        {

            int yeniSezonNo = secilenDizi.Sezonlar.Count + 1;

            Sezon yeniSezon = new Sezon(yeniSezonNo);

            secilenDizi.SezonEkle(yeniSezon);
            secilenDizi.SezonSayisiniGuncelle();
            secilenDizi.BolumSayisiniGuncelle();

            cmbSezon.Items.Add("Sezon " + yeniSezonNo);

            cmbSezon.SelectedIndex = cmbSezon.Items.Count - 1;

            MessageBox.Show("Sezon başarıyla eklendi!");
        }

        private void btnBolumEkle_Click(object sender, EventArgs e)
        {

            if (cmbSezon.SelectedIndex == -1)
            {
                MessageBox.Show("Önce bir sezon seçmelisin!");
                return;
            }

            int bolumSayisi;

            if (!int.TryParse(txtBolumSayisi.Text, out bolumSayisi) || bolumSayisi <= 0)
            {
                MessageBox.Show("Geçerli bir bölüm sayısı giriniz!");
                return;
            }

            Sezon secilenSezon = secilenDizi.Sezonlar[cmbSezon.SelectedIndex];

            for (int i = 0; i < bolumSayisi; i++)
            {
                int yeniBolumNo = secilenSezon.Bolumler.Count + 1;

                Bolum yeniBolum = new Bolum(yeniBolumNo, yeniBolumNo + ". Bölüm");

                secilenSezon.BolumEkle(yeniBolum);
            }

            secilenDizi.BolumSayisiniGuncelle();

            cmbSezon_SelectedIndexChanged(null, null);

            txtBolumSayisi.Clear();

            MessageBox.Show(bolumSayisi + " bölüm başarıyla eklendi!");

        }

        private void btnBolumSil_Click(object sender, EventArgs e)
        {

            if (cmbSezon.SelectedIndex == -1)
            {
                MessageBox.Show("Önce bir sezon seçmelisin!");
                return;
            }

            if (lstBolumler.SelectedIndex == -1)
            {
                MessageBox.Show("Silmek için bir bölüm seçmelisin!");
                return;
            }

            Sezon secilenSezon = secilenDizi.Sezonlar[cmbSezon.SelectedIndex];

            secilenSezon.Bolumler.RemoveAt(lstBolumler.SelectedIndex);
            secilenDizi.BolumSayisiniGuncelle();

            lstBolumler.Items.RemoveAt(lstBolumler.SelectedIndex);

            MessageBox.Show("Bölüm başarıyla silindi!");
        }

        private void cmbSezon_SelectedIndexChanged(object sender, EventArgs e)
        {

            lstBolumler.Items.Clear();

            if (cmbSezon.SelectedIndex == -1)
            {
                return;
            }

            Sezon secilenSezon = secilenDizi.Sezonlar[cmbSezon.SelectedIndex];

            foreach (Bolum bolum in secilenSezon.Bolumler)
            {
                lstBolumler.Items.Add(
                   bolum.BolumNo + ". " + bolum.BolumAdi +
(bolum.Izlendi ? " ✓ İzLENDİ" : " - İzlenmedi")
                );
            }
        }

        private void btnIzlendi_Click(object sender, EventArgs e)
        {

            if (lstBolumler.SelectedIndex == -1)
            {
                MessageBox.Show("Önce bir bölüm seçmelisin!");
                return;
            }

            Sezon secilenSezon = secilenDizi.Sezonlar[cmbSezon.SelectedIndex];

            Bolum secilenBolum = secilenSezon.Bolumler[lstBolumler.SelectedIndex];

            secilenBolum.IzlendiOlarakIsaretle();
            secilenDizi.TumBolumlerIzlendiMiKontrolEt();
            cmbSezon_SelectedIndexChanged(null, null);

            MessageBox.Show("Bölüm izlendi olarak işaretlendi!");
        }

        private void btnSezonSil_Click(object sender, EventArgs e)
        {

            if (cmbSezon.SelectedIndex == -1)
            {
                MessageBox.Show("Silmek için bir sezon seçmelisin!");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçilen sezonu ve içindeki bölümleri silmek istiyor musunuz?",
                "Sezon Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap == DialogResult.Yes)
            {
                int secilenIndex = cmbSezon.SelectedIndex;

                secilenDizi.Sezonlar.RemoveAt(secilenIndex);
                secilenDizi.SezonSayisiniGuncelle();
                secilenDizi.BolumSayisiniGuncelle();

                cmbSezon.Items.RemoveAt(secilenIndex);

                lstBolumler.Items.Clear();

                MessageBox.Show("Sezon başarıyla silindi!");
            }
        }

        private void SezonBolumYonetimi_Load(object sender, EventArgs e)
        {

        }
    }
}




