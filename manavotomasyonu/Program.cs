using System;
using System.Collections;

namespace Main
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // yardım adlındı
            ArrayList halMeyve = new ArrayList() { "ELMA", "ARMUT", "MUZ" };
            ArrayList halSebze = new ArrayList() { "PATATES", "PATLICAN", "MARUL" };
            ArrayList manavMeyve = new ArrayList();
            ArrayList manavMeyveKilo = new ArrayList();
            ArrayList manavSebze = new ArrayList();
            ArrayList manavSebzeKilo = new ArrayList();
            ArrayList musteri = new ArrayList();
            ArrayList musteriKilo = new ArrayList();

       
            while (true)
            {
                Console.WriteLine("\nHALE HOŞGELDİNİZ");
                Console.WriteLine("Meyve için M, Sebze için S, Çıkış için Ç seçiniz:");
                string secim = Console.ReadLine().ToUpper();

                if (secim == "M")
                    HalUrunSec(halMeyve, manavMeyve, manavMeyveKilo);
                else if (secim == "S")
                    HalUrunSec(halSebze, manavSebze, manavSebzeKilo);
                else if (secim == "Ç")
                    break;
                else
                {
                    Console.WriteLine("Hatalı Seçim!!");
                    continue;
                }

                Console.WriteLine("Başka arzunuz var mı? E/H");
                string cevap = Console.ReadLine().ToUpper();
                if (cevap != "E") break;
            }

         
            while (true)
            {
                Console.WriteLine("\nMANAVA HOŞGELDİNİZ");
                Console.WriteLine("Meyve için M, Sebze için S, Çıkış için Ç seçiniz:");
                string secim = Console.ReadLine().ToUpper();

                ArrayList manavListe = null;
                ArrayList manavListeKilo = null;

                if (secim == "M")
                {
                    manavListe = manavMeyve;
                    manavListeKilo = manavMeyveKilo;
                }
                else if (secim == "S")
                {
                    manavListe = manavSebze;
                    manavListeKilo = manavSebzeKilo;
                }
                else if (secim == "Ç")
                    break;
                else
                {
                    Console.WriteLine("Hatalı seçim!!");
                    continue;
                }

                if (manavListe.Count == 0)
                {
                    Console.WriteLine("Maalesef manavda ürün yok!");
                    continue;
                }

                // Manavdaki ürünleri göster
                //yardım alındı
                for (int i = 0; i < manavListe.Count; i++)
                    Console.WriteLine($"{i + 1}-{manavListe[i]} : {manavListeKilo[i]} kg");

                //yardım alındı

                Console.WriteLine("Ürün ve kilo (örnek: Elma 5):");
                string input = Console.ReadLine().ToUpper();
                string[] parts = input.Split(' ');

                if (parts.Length != 2)
                {
                    Console.WriteLine("Hatalı giriş! Örn: Elma 5");
                    continue;
                }

                string urun = parts[0];
                int kilo = Convert.ToInt32(parts[1]);

                int urunIndex = manavListe.IndexOf(urun);
                if (urunIndex != -1)
                {
                    int mevcutKilo = (int)manavListeKilo[urunIndex];
                    if (kilo <= mevcutKilo)
                    {
                        manavListeKilo[urunIndex] = mevcutKilo - kilo;

                        if (musteri.Contains(urun))
                        {
                            int idx = musteri.IndexOf(urun);
                            musteriKilo[idx] = (int)musteriKilo[idx] + kilo;
                        }
                        else
                        {
                            musteri.Add(urun);
                            musteriKilo.Add(kilo);
                        }
                    }
                    else
                        Console.WriteLine("Yeterli miktar yok!");
                }
                else
                {
                    Console.WriteLine("Ürün manavda yok!");
                }

                Console.WriteLine("Başka arzunuz var mı? E/H");
                string cevap = Console.ReadLine().ToUpper();
                if (cevap != "E") break;
            }

     
            Console.WriteLine("\nMÜŞTERİ ALIŞVERİŞ LİSTESİ:");
            for (int i = 0; i < musteri.Count; i++)
                Console.WriteLine($"{musteri[i]} : {musteriKilo[i]} kg");
        }

        //yardım alındı
        static void HalUrunSec(ArrayList halListe, ArrayList manavListe, ArrayList manavKilo)
        {
            for (int i = 0; i < halListe.Count; i++)
                Console.WriteLine($"{i + 1}-{halListe[i]}");

            Console.WriteLine("Ürün numarası:");
            int secim = Convert.ToInt32(Console.ReadLine()) - 1;

            if (secim >= 0 && secim < halListe.Count)
            {
                string urun = halListe[secim].ToString().ToUpper();
                Console.WriteLine("Kaç kilo istersiniz?");
                int kilo = Convert.ToInt32(Console.ReadLine());

                if (manavListe.Contains(urun))
                {
                    int idx = manavListe.IndexOf(urun);
                    manavKilo[idx] = (int)manavKilo[idx] + kilo;
                }
                else
                {
                    manavListe.Add(urun);
                    manavKilo.Add(kilo);
                }
            }
            else
                Console.WriteLine("Hatalı ürün seçimi!!");
        }
    }
}
