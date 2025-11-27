using System;
using System.Collections;
using System.Collections.Generic;

namespace OkulKayitSistemi
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> ogrenciListesi = new Dictionary<int, string>();
            ArrayList sistemLoglari = new ArrayList();

            ogrenciListesi.Add(101, "Ahmet Yılmaz");
            ogrenciListesi.Add(102, "Ayşe Demir");
            sistemLoglari.Add("Sistem başlatıldı");
            sistemLoglari.Add(DateTime.Now);

            while (true)
            {
                Console.WriteLine("\n--- ÖĞRENCİ SİSTEMİ ---");
                Console.WriteLine("1. Yeni Öğrenci Ekle");
                Console.WriteLine("2. No ile Öğrenci Sorgula");
                Console.WriteLine("3. Sistem Loglarını (ArrayList) Gör");
                Console.WriteLine("4. Çıkış");
                Console.Write("Seçim: ");
                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    Console.Write("Okul No Giriniz: ");
                    int no = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Öğrenci Adı Giriniz: ");
                    string ad = Console.ReadLine();

                    if (!ogrenciListesi.ContainsKey(no))
                    {
                        ogrenciListesi.Add(no, ad);
                        Console.WriteLine("Öğrenci eklendi.");
                        sistemLoglari.Add(no + " numaralı öğrenci eklendi.");
                    }
                    else
                    {
                        Console.WriteLine("Bu numara zaten kayıtlı!");
                        sistemLoglari.Add("Hatalı kayıt denemesi: " + no);
                    }
                }
                else if (secim == "2")
                {
                    Console.Write("Sorgulanacak No: ");
                    int no = Convert.ToInt32(Console.ReadLine());

                    if (ogrenciListesi.ContainsKey(no))
                    {
                        Console.WriteLine("Bulunan Öğrenci: " + ogrenciListesi[no]);
                        sistemLoglari.Add(no + " sorgulandı.");
                    }
                    else
                    {
                        Console.WriteLine("Öğrenci bulunamadı.");
                    }
                }
                else if (secim == "3")
                {
                    Console.WriteLine("--- LOGLAR (ArrayList) ---");
                    foreach (var log in sistemLoglari)
                    {
                        Console.WriteLine(log);
                    }
                }
                else if (secim == "4")
                {
                    break;
                }
            }
        }
    }
}