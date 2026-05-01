using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Rud
{
    public class Inimene
    {
        public string Nimi { get; set; }

        public virtual void Kirjelda()
        {
            Console.WriteLine($"Nimi: {Nimi}");
        }
    }

    public class KooliJuhtimine
    {
        public List<Inimene> Inimesed { get; set; } = new List<Inimene>();

        public void LisaInimene(Inimene inimene)
        {
            Inimesed.Add(inimene);
        }

        public void OtsiNimeJärgi(string otsitavNimi)
        {
            foreach (var inimene in Inimesed)
            {
                if (inimene.Nimi.Contains(otsitavNimi))
                {
                    inimene.Kirjelda();
                }
            }
        }
    }
}

