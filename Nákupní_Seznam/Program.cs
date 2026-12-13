using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nákupní_Seznam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine();
        }
        public class Poloska
        {
            public string Nazev { get; set; }
            public double Cena { get; set; }
            public int Pocet { get; set; }

            public Poloska(string nazev, double cena, int pocet)
            {
                Nazev = nazev;
                Cena = cena;
                Pocet = pocet;

            }
            public double Celkem()
            {
                return Cena * Pocet;
            }
        }
    }
}
