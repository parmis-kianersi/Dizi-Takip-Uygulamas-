using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dizi_takip_projesi.Models
{

   
        public class Bolum : Izlenebilir
        {
            private int bolumNo;
            private string bolumAdi;
            private bool izlendi;

            public int BolumNo
            {
                get { return bolumNo; }
                set { bolumNo = value; }
            }

            public string BolumAdi
            {
                get { return bolumAdi; }
                set { bolumAdi = value; }
            }

            public bool Izlendi
            {
                get { return izlendi; }
                set { izlendi = value; }
            }
        public Bolum()
        {
        }
        public Bolum(int no, string ad)
            {
                BolumNo = no;
                BolumAdi = ad;
                Izlendi = false;
            }

            public void IzlendiOlarakIsaretle()
            {
                Izlendi = true;
            }

            public void IzlenmediOlarakIsaretle()
            {
                Izlendi = false;
            }
        }
    }


