
using OOP_Praktikum.OOP_Praktikum;
using System;
using System.Collections.Generic;

namespace OOP_Praktikum
{
    class StartPage
    {
        static void Main(string[] args)
        {
            List<IKujund> kujundid = new List<IKujund>();

            while (true)
            {
                Console.WriteLine("\nGEOMEETRILISED KUJUNDID");
                Console.WriteLine("1 - Ruut");
                Console.WriteLine("2 - Ring");
                Console.WriteLine("3 - Kolmnurk");
                Console.WriteLine("4 - Ristkülik");
                Console.WriteLine("5 - Täisnurkne kolmnurk");
                Console.WriteLine("0 - Välju ja näita statistikat");
                Console.Write("Vali number: ");

                string valik = Console.ReadLine();
                if (valik == "0") break;

                switch (valik)
                {
                    case "1":
                        Console.Write("Sisesta ruudu külg: ");
                        if (double.TryParse(Console.ReadLine(), out double k) && k > 0)
                            kujundid.Add(new Ruut(k));
                        else Console.WriteLine(" Viga: Sisesta positiivne number!");
                        break;

                    case "2":
                        Console.Write("Sisesta ringi raadius: ");
                        if (double.TryParse(Console.ReadLine(), out double r) && r > 0)
                            kujundid.Add(new Ring(r));
                        else Console.WriteLine(" Viga: Sisesta positiivne number!");
                        break;

                    case "3":
                        Console.Write("Külg A: "); double.TryParse(Console.ReadLine(), out double a);
                        Console.Write("Külg B: "); double.TryParse(Console.ReadLine(), out double b);
                        Console.Write("Külg C: "); double.TryParse(Console.ReadLine(), out double c);
                        var kolm = new Kolmnurk(a, b, c);
                        if (kolm.Tüüp != KolmnurgaTüüp.Vigane) kujundid.Add(kolm);
                        else Console.WriteLine(" Viga: Sellist kolmnurka ei ole olemas!");
                        break;

                    case "4":
                        Console.Write("Pikkus: "); double.TryParse(Console.ReadLine(), out double p);
                        Console.Write("Laius: "); double.TryParse(Console.ReadLine(), out double l);
                        if (p > 0 && l > 0) kujundid.Add(new Ristkülik(p, l));
                        else Console.WriteLine(" Viga: Sisesta positiivsed arvud!");
                        break;

                    case "5":
                        Console.Write("Kaatet A: "); double.TryParse(Console.ReadLine(), out double kA);
                        Console.Write("Kaatet B: "); double.TryParse(Console.ReadLine(), out double kB);
                        if (kA > 0 && kB > 0) kujundid.Add(new TäisnurkneKolmnurk(kA, kB));
                        else Console.WriteLine("Viga: Sisesta positiivsed arvud!");
                        break;

                    default:
                        Console.WriteLine("Tundmatu valik!");
                        break;
                }
            }

            Console.WriteLine("\n--- TULEMUSED ---");
            double summa = 0;
            foreach (var kujund in kujundid)
            {
                double s = kujund.ArvutaPindala();
                summa += s;
                string lisa = (kujund is Kolmnurk k) ? $"({k.Tüüp})" : "";
                Console.WriteLine($"{kujund.GetType().Name,-20} | Pindala: {s,8:F2} | Ümbermõõt: {kujund.ArvutaÜmbermõõt(),8:F2} {lisa}");
            }
            Console.WriteLine($"\nKujundite kogupindala: {summa:F2}");
        }
    }
}