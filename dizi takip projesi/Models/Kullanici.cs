using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dizi_takip_projesi.Models
{
    
        public class Kullanici
        {
            private string kullaniciAdi;
            private List<Dizi> izlemeListesi;
            private List<Dizi> favoriler;

            public string KullaniciAdi
            {
                get { return kullaniciAdi; }
                set { kullaniciAdi = value; }
            }

            public List<Dizi> IzlemeListesi
            {
                get { return izlemeListesi; }
                set { izlemeListesi = value; }
            }

            public List<Dizi> Favoriler
            {
                get { return favoriler; }
                set { favoriler = value; }
            }

            public Kullanici(string ad)
            {
                KullaniciAdi = ad;
                IzlemeListesi = new List<Dizi>();
                Favoriler = new List<Dizi>();
            }

            public void DiziEkle(Dizi dizi)
            {
                IzlemeListesi.Add(dizi);
            }

            public void FavoriEkle(Dizi dizi)
            {
                if (!Favoriler.Contains(dizi))
                {
                    Favoriler.Add(dizi);
                    dizi.FavoriyeEkle();
                }
            }

            public void FavoriSil(Dizi dizi)
            {
                Favoriler.Remove(dizi);
                dizi.FavoridenCikar();
            }
        }
    }

