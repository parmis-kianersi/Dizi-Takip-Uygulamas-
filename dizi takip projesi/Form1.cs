
using dizi_takip_projesi;
using dizi_takip_projesi.Models;


namespace dizi_takip_projesi
{
    public partial class FrmAnaSayfa : Form
    {
        private DiziYonetimi diziYonetimi = new DiziYonetimi();
        private VeriYonetimi veriYonetimi = new VeriYonetimi();
        public FrmAnaSayfa()
        {
            InitializeComponent();
            cmbIzlemeDurumu.Items.Add("İzlenecek");
            cmbIzlemeDurumu.Items.Add("İzleniyor");
            cmbIzlemeDurumu.Items.Add("Tamamlandı");
            cmbIzlemeDurumu.Items.Add("Bırakıldı");

            cmbIzlemeDurumu.DropDownStyle = ComboBoxStyle.DropDownList;

            List<Dizi> kayitliDiziler = veriYonetimi.Yukle();

            foreach (Dizi dizi in kayitliDiziler)
            {
                diziYonetimi.DiziEkle(dizi);
            }

            lstDiziler.Items.Clear();

            foreach (Dizi dizi in diziYonetimi.TumDizileriGetir())
            {
                lstDiziler.Items.Add(dizi.Ad);
            }

        }

        private void btnDiziEkle_Click(object sender, EventArgs e)
        {
            DiziEkle form = new DiziEkle();

            if (form.ShowDialog() == DialogResult.OK)
            {
                diziYonetimi.DiziEkle(form.EklenenDizi);
                veriYonetimi.Kaydet(diziYonetimi.TumDizileriGetir());

                lstDiziler.Items.Clear();

                foreach (var dizi in diziYonetimi.TumDizileriGetir())
                {
                    lstDiziler.Items.Add(dizi.Ad);
                }
                MessageBox.Show("Dizi ana listeye eklendi!");
            }
        }

        private void cmbIzlemeDurumu_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (lstDiziler.SelectedIndex == -1)
            {
                return;
            }

            if (cmbIzlemeDurumu.SelectedIndex == -1)
            {
                return;
            }

            var diziler = diziYonetimi.TumDizileriGetir();

            Dizi secilenDizi = diziler[lstDiziler.SelectedIndex];

            secilenDizi.Durum = (IzlemeDurumu)cmbIzlemeDurumu.SelectedIndex;

            veriYonetimi.Kaydet(diziler);

            MessageBox.Show("İzleme durumu güncellendi!");

        }

        private void lstDiziler_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (lstDiziler.SelectedIndex == -1)
            {
                return;
            }

            string secilenAd = lstDiziler.SelectedItem.ToString();

            Dizi secilenDizi = null;

            foreach (Dizi dizi in diziYonetimi.TumDizileriGetir())
            {
                if (dizi.Ad == secilenAd)
                {
                    secilenDizi = dizi;
                    break;
                }
            }

            if (secilenDizi == null)
            {
                return;
            }

            lblDiziDetay.Text =
                "Dizi Adı: " + secilenDizi.Ad + "\n" +
                "Tür: " + secilenDizi.Tur + "\n" +
                "Yayın Yılı: " + secilenDizi.Yil + "\n" +
                "Sezon Sayısı: " + secilenDizi.SezonSayisi + "\n" +
                "Bölüm Sayısı: " + secilenDizi.BolumSayisi + "\n" +
                "İzleme Durumu: " + secilenDizi.Durum;


            cmbIzlemeDurumu.SelectedIndex = (int)secilenDizi.Durum;

            if (secilenDizi.Favori)
            {
                btnFavori.Text = "♥ Favorilerden Çıkar";
            }
            else
            {
                btnFavori.Text = "♡ Favorilere Ekle";
            }


        }

        private void btnFavori_Click(object sender, EventArgs e)
        {

            if (lstDiziler.SelectedIndex == -1)
            {
                MessageBox.Show("Önce bir dizi seçmelisin!");
                return;
            }

            var diziler = diziYonetimi.TumDizileriGetir();

            Dizi secilenDizi = diziler[lstDiziler.SelectedIndex];

            if (secilenDizi.Favori == false)
            {
                secilenDizi.FavoriyeEkle();
                btnFavori.Text = "♥ Favorilerden Çıkar";
                MessageBox.Show("Dizi favorilere eklendi!");
            }
            else
            {
                secilenDizi.FavoridenCikar();
                btnFavori.Text = "♡ Favorilere Ekle";
                MessageBox.Show("Dizi favorilerden çıkarıldı!");
            }

            veriYonetimi.Kaydet(diziler);

        }

        private void btnFavoriler_Click(object sender, EventArgs e)
        {
            lstDiziler.Items.Clear();

            foreach (var dizi in diziYonetimi.TumDizileriGetir())
            {
                if (dizi.Favori)
                {
                    lstDiziler.Items.Add(dizi.Ad);
                }
            }
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            lstDiziler.Items.Clear();

            foreach (var dizi in diziYonetimi.TumDizileriGetir())
            {
                lstDiziler.Items.Add(dizi.Ad);
            }
        }

        private void btnIzlemeListem_Click(object sender, EventArgs e)
        {
            lstDiziler.Items.Clear();

            foreach (var dizi in diziYonetimi.TumDizileriGetir())
            {
                if (dizi.Durum == IzlemeDurumu.Izlenecek ||
                    dizi.Durum == IzlemeDurumu.Izleniyor)
                {
                    lstDiziler.Items.Add(dizi.Ad);
                }
            }
        }

        private void btnDiziSil_Click(object sender, EventArgs e)
        {

            if (lstDiziler.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen silmek için bir dizi seçin!");
                return;
            }

            string secilenAd = lstDiziler.SelectedItem.ToString();

            DialogResult cevap = MessageBox.Show(
                secilenAd + " dizisini silmek istiyor musunuz?",
                "Dizi Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap == DialogResult.Yes)
            {
                Dizi silinecekDizi = null;

                foreach (Dizi dizi in diziYonetimi.TumDizileriGetir())
                {
                    if (dizi.Ad == secilenAd)
                    {
                        silinecekDizi = dizi;
                        break;
                    }
                }

                if (silinecekDizi != null)
                {
                    diziYonetimi.DiziSil(silinecekDizi);

                    veriYonetimi.Kaydet(
                        diziYonetimi.TumDizileriGetir()
                    );

                    lstDiziler.Items.RemoveAt(lstDiziler.SelectedIndex);

                    MessageBox.Show("Dizi başarıyla silindi!");
                }
            }

        }

        private void btnSezonBolum_Click(object sender, EventArgs e)
        {
            
            if (lstDiziler.SelectedIndex == -1)
            {
                MessageBox.Show("Önce bir dizi seçmelisin!");
                return;
            }

            Dizi secilenDizi = diziYonetimi.TumDizileriGetir()[lstDiziler.SelectedIndex];

            SezonBolumYonetimi form = new SezonBolumYonetimi(secilenDizi);

            form.ShowDialog();
            lstDiziler_SelectedIndexChanged(null, null);
            veriYonetimi.Kaydet(diziYonetimi.TumDizileriGetir());
        }
    }
    }

