using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Rud.Enum;

namespace OOP_Rud
{
    public class Üliõpilane : Õpilane
    {
        public string Eriala { get; set; }

        public override void Kirjelda()
        {
            Console.WriteLine($"Üliõpilane: kursus {Klass}, ja minu nimi {Nimi} ja minu eriala {Staatus}");
        }
    }
}

