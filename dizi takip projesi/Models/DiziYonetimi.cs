using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dizi_takip_projesi.Models
{
   
        public class DiziYonetimi
        {
            private List<Dizi> diziler;

            public List<Dizi> Diziler
            {
                get { return diziler; }
            }

            public DiziYonetimi()
            {
                diziler = new List<Dizi>();
            }

            public void DiziEkle(Dizi dizi)
            {
                diziler.Add(dizi);
            }

            public void DiziSil(Dizi dizi)
            {
                diziler.Remove(dizi);
            }

            public Dizi DiziAra(string ad)
            {
                return diziler.FirstOrDefault(
                    x => x.Ad.ToLower() == ad.ToLower()
                );
            }

            public List<Dizi> TumDizileriGetir()
            {
                return diziler;
            }
        }
    }

