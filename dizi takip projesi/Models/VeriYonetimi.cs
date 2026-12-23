using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace dizi_takip_projesi.Models
{
   
        public class VeriYonetimi
        {
            private string dosyaYolu = "diziler.json";

            public void Kaydet(List<Dizi> diziler)
            {
                string json = JsonSerializer.Serialize(
                    diziler,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                File.WriteAllText(dosyaYolu, json);
            }

            public List<Dizi> Yukle()
            {
                if (File.Exists(dosyaYolu))
                {
                    string json = File.ReadAllText(dosyaYolu);

                    return JsonSerializer.Deserialize<List<Dizi>>(json);
                }

                return new List<Dizi>();
            }
        }
    }
