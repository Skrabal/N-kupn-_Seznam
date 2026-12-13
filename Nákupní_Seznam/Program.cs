using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nákupní_Seznam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===Nákupní seznam===");
            Console.WriteLine($"dnes je {DateTime.Today.ToShortDateString()}");

            Console.WriteLine("Co koupit");
            string vstup = Console.ReadLine();
            string[] nazvyxd=vstup.Split(',');


            const string SOUBOR = "nakup.txt";


            Dictionary<string, int> cenik = new Dictionary<string, int>();
            cenik.Add("Máslo", 60);
            cenik.Add("Radegast", 30);
            cenik.Add("Rohlik", 3);
            cenik.Add("Mléko", 30);


            if (File.Exists(SOUBOR))
            {
                Console.WriteLine("minulý nákup");
                Console.WriteLine(File.ReadAllText(SOUBOR));
            }
        }

        const int ROZPOCET = 300;


        }
    public class Polozka
        {
            public string Nazev { get; set; }
            public double Cena { get; set; }
            public int Pocet { get; set; }

        public Polozka(string nazev, double cena, int pocet)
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
