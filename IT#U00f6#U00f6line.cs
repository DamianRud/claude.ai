using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Rud
{
    public class Õpilane : Isik, ITööline 
    {

        public string Kool { get; set; }
        public int Klass { get; set; }
        public double KeskmineHinne { get; set; }
        public int puudumised { get; set; } = 0;
        public bool KasOnsotsTõend { get; set; } = false;
        public Õppevorm Staatus { get; set; }
        public TööTüüp VäljamakseTüüp { get; set; } = TööTüüp.Palk;


        public string Õppevorm { get; set; }
        public void Õpi()
        {
            Console.WriteLine($"Üliõpilane: kursus {Klass}, nimi {Nimi}, eriala {Staatus}");
        }

        public override void Kirjelda()
        {
            Console.WriteLine($"Mina olen õpilane {Nimi} ja käin {Klass} . Klass");
        }

        public double ArvutaPalk()

        {
            double põhitoetus = 0;
            double eritoetus = 0;

            if (KeskmineHinne >= 3.8 && puudumised <= 30)
            {
                põhitoetus += 60;

            }
            if (KasOnsotsTõend)
            {
                eritoetus += 120;
            }
            return põhitoetus + eritoetus;

        }

        public Õpilane() : base()
        {

        }
        public Õpilane(string nimi, string kool, int klass, int sünniaasta) : base(nimi)
        {
            Nimi = nimi;
            Kool = kool;
            Klass = klass;
            Sünniaasta = sünniaasta;

        }
    }
}



