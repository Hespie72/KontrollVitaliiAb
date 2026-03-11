using System;
using System.Collections.Generic;
using System.Text;

namespace KontrollVitaliiAb
{
    internal class Subfunktsion
    {
        public static void TaksoKalkulaator()
        {
            while (true)
            {

                try
                {
                    Console.WriteLine("Sisesta kilomeetri hind: ");
                    double KMHind = double.Parse(Console.ReadLine());
                    Console.WriteLine("Kui palju KM sa tahad käia autoga: ");
                    double KM = double.Parse(Console.ReadLine());
                    Console.WriteLine("Kui palju maksab sisseistumistasu: ");
                    double sisse = double.Parse(Console.ReadLine());
                    double vastus = sisse + (KMHind * KM);
                    Console.WriteLine($"Hind on {vastus} € ");
                    break;
                }
                catch (Exception e)
                {

                    Console.WriteLine(e);
                }
            }
        }
        public static void HindaKellaaega()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("Sisesta kellaaja (23:25:04): ");
                    string vrem = Console.ReadLine();
                    int count = vrem.Length;
                    if (count == 8 && vrem[2] == ':' && vrem[5] == ':')
                    {
                        string vastus1 = vrem.Substring(0, 2);
                        string vastus2 = vrem.Substring(3, 2);
                        string vastus3 = vrem.Substring(6, 2);
                        Console.WriteLine($"Kell on täpselt {vastus1} tundi, {vastus2} minutit ja {vastus3} sekundit.");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Palun sisesta 8 pikkus arv ':'ga (23:25:04) ");
                    }
                }
                catch (Exception m)
                {

                    Console.WriteLine(m);
                }

            }
        }
        public static void TaringuStatistika()
        {
            List<int> kub = new List<int>();
            int kuus = 0;
            Random rnd = new Random();
            for (int i = 0; i <= 9; i++)
            {
                int result = rnd.Next(0, 7);
                kub.Add(result);
                if (result == 6)
                {
                    kuus++;
                }
            }
            foreach (int i in kub)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine(kub);
        }
        public static void ArvutaRing(double radius)
        {
            double S = Math.PI * radius * radius;
            double Okr = 2 * Math.PI * radius;
            Console.WriteLine($"{S}, {Okr}");
        }
        

    }
}
