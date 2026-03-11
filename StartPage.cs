using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;
Console.OutputEncoding = Encoding.UTF8;

namespace KontrollVitaliiAb
{
    public class StartPage
    {
        public static void Main()
        {
            while (true)
            {
                Console.WriteLine("Sisesta \n 1. TaksoKalkulaator \n 2. HindaKellaaega \n 3. TaringuStatistika \n 4. ArvutaRing ");
                int valik = int.Parse(Console.ReadLine());
                if (valik == 1)
                {
                    Subfunktsion.TaksoKalkulaator(); break;
                }
                else if (valik == 2)
                {
                    Subfunktsion.HindaKellaaega(); break;
                }
                else if (valik == 3)
                {
                    Subfunktsion.TaringuStatistika(); break;
                }
                else if (valik == 4)
                {
                    Console.WriteLine("Sisesta radius");
                    double radius = double.Parse(Console.ReadLine());
                    Subfunktsion.ArvutaRing(radius);
                    break;
                }
                else
                {
                    Console.WriteLine("Palun sisesta 1-4");
                }
            }
            
        }
    }
}