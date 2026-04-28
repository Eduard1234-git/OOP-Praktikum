using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Praktikum
{
    public class TäisnurkneKolmnurk : IKujund
    {
        public double A { get; set; }
        public double B { get; set; }

        public TäisnurkneKolmnurk(double a, double b)
        {
            A = a; B = b;
        }

        public double ArvutaPindala() => (A * B) / 2;

        public double ArvutaÜmbermõõt()
        {
            double c = Math.Sqrt(A * A + B * B); 
            return A + B + c;
        }
    }
}
