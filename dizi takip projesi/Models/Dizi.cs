
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dizi_takip_projesi.Models
{


    public class Dizi : Icerik, Puanlanabilir
    {
        private int sezonSayisi;
        private int bolumSayisi;
        private List<Sezon> sezonlar;
        private int puan;
        private bool favori;
        private IzlemeDurumu durum;

        public IzlemeDurumu Durum
        {
            get { return durum; }
            set { durum = value; }
        }
        public int SezonSayisi
        {
            get { return sezonSayisi; }
            set { sezonSayisi = value; }
        }

        public int BolumSayisi
        {
            get { return bolumSayisi; }
            set { bolumSayisi = value; }
        }

        public List<Sezon> Sezonlar
        {
            get { return sezonlar; }
            set { sezonlar = value; }
        }

        public int Puan
        {
            get { return puan; }
            set { puan = value; }
        }

        public bool Favori
        {
            get { return favori; }
            set { favori = value; }
        }

        public Dizi()
        {
            Sezonlar = new List<Sezon>();
            Favori = false;
            Puan = 0;
            Durum = IzlemeDurumu.Izlenecek;
        }
        public Dizi(string ad, string tur, int yil, int sezonSayisi, int bolumSayisi) : this()
        {
            Ad = ad;
            Tur = tur;
            Yil = yil;
            SezonSayisi = sezonSayisi;
            BolumSayisi = bolumSayisi;
        }

        public void SezonEkle(Sezon sezon)
        {
            Sezonlar.Add(sezon);
            SezonSayisi = Sezonlar.Count;
        }
        public void SezonSayisiniGuncelle()
        {
            SezonSayisi = Sezonlar.Count;
        }

        public void BolumSayisiniGuncelle()
        {
            int toplam = 0;

            foreach (Sezon sezon in Sezonlar)
            {
                toplam += sezon.Bolumler.Count;
            }

            BolumSayisi = toplam;
        }

        public void PuanVer(int puan)
        {
            if (puan >= 1 && puan <= 10)
            {
                Puan = puan;
            }
        }

        public void FavoriyeEkle()
        {
            Favori = true;
        }

        public void FavoridenCikar()
        {
            Favori = false;
        }

        public override string BilgiGoster()
        {
            return Ad + " - " + Tur + " - " + Yil
                   + " - " + SezonSayisi + " sezon"
                   + " - Puan: " + Puan;
        }
            
    public void TumBolumlerIzlendiMiKontrolEt()
        {
            int toplamBolum = 0;
            int izlenenBolum = 0;

            foreach (Sezon sezon in Sezonlar)
            {
                foreach (Bolum bolum in sezon.Bolumler)
                {
                    toplamBolum++;

                    if (bolum.Izlendi)
                    {
                        izlenenBolum++;
                    }
                }
            }

            if (toplamBolum == 0 || izlenenBolum == 0)
            {
                Durum = IzlemeDurumu.Izlenecek;
            }
            else if (izlenenBolum == toplamBolum)
            {
                Durum = IzlemeDurumu.Tamamlandi;
            }
            else
            {
                Durum = IzlemeDurumu.Izleniyor;
            }
        }
    } }
    

