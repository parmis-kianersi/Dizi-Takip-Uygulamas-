using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dizi_takip_projesi.Models
{
   
        public abstract class Icerik
        {
            private string ad;
            private string tur;
            private int yil;

            public string Ad
            {
                get { return ad; }
                set { ad = value; }
            }

            public string Tur
            {
                get { return tur; }
                set { tur = value; }
            }

            public int Yil
            {
                get { return yil; }
                set { yil = value; }
            }

            public abstract string BilgiGoster();
        }
    }

