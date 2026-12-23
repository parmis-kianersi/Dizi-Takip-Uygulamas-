using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dizi_takip_projesi.Models
{
   
        public interface Puanlanabilir
        {
            void PuanVer(int puan);
            void FavoriyeEkle();
            void FavoridenCikar();
        }
    }

