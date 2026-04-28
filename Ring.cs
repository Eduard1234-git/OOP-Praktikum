using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Praktikum
{
    public class Ring : IKujund
    {
        public double Raadius { get; set; }

        public Ring(double raadius)
        {
            Raadius = raadius;
        }

        public double ArvutaPindala() => Math.PI * Math.Pow(Raadius, 2);
        public double ArvutaÜmbermõõt() => 2 * Math.PI * Raadius;
    }
}
