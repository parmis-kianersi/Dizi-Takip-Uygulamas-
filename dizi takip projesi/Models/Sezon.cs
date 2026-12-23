using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dizi_takip_projesi.Models
{
   
        public class Sezon
        {
            private int sezonNo;
            private List<Bolum> bolumler;

            public int SezonNo
            {
                get { return sezonNo; }
                set { sezonNo = value; }
            }

            public List<Bolum> Bolumler
            {
                get { return bolumler; }
                set { bolumler = value; }
            }

        public Sezon()
        {
            Bolumler = new List<Bolum>();
        }

        public Sezon(int no) : this()
        {
            SezonNo = no;
        }

        public void BolumEkle(Bolum bolum)
            {
                Bolumler.Add(bolum);
            }
        }
    }

