using System.IO;
using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Rud.Enum;

namespace OOP_Rud
{
    public class Koolihaldus
    {
        // Kapseldatud list
        private List<Isik> inimesed = new List<Isik>();

        public void LisaInimene(Isik isik)
        {
            inimesed.Add(isik);
        }

        // Harjutus 6: ülelaaditud meetod – lisab terve listi korraga
        public void LisaInimene(List<Isik> uuedInimesed)
        {
            inimesed.AddRange(uuedInimesed);
        }

        public void KuvaKõik()
        {
            Console.WriteLine("\n--- KOOLI NIMEKIRI ---");
            foreach (var isik in inimesed)
            {
                // Polümorfism töötab siin – käivitatakse õige Kirjelda() meetod
                isik.Kirjelda();
            }
        }

        // 1. Otsing nime järgi (string)
        public void Otsi(string otsitavNimi)
        {
            Console.WriteLine($"\nOtsime nime: {otsitavNimi}");
            foreach (var isik in inimesed)
            {
                if (isik.Nimi.Contains(otsitavNimi))
                    isik.Kirjelda();
            }
        }

        // 2. Otsing sünniaasta järgi (int)
        public void Otsi(int sünniaasta)
        {
            Console.WriteLine($"\nOtsime kedagi, kes on sündinud aastal: {sünniaasta}");
            // Eeldame, et Isik klassis on olemas Sünniaasta väli'

            Console.WriteLine($"--- OTSINGU TULEMUSED (Sünniaasta: {sünniaasta})---");
            bool leitud = false;

            foreach (var isik in inimesed)
            {
                if (isik.Sünniaasta == sünniaasta) ;
                {
                    isik.Kirjelda();
                    Console.WriteLine("--------------");
                    leitud = true;
                    {
                        if (!leitud)
                        {
                            Console.WriteLine($"Aastal {sünniaasta} sündinud isikud nimekirjas ei ole");

                        }

                    }
                }
            }

        }

        // Harjutus 7: salvestab kõikide isikute Kirjelda() väljundi tekstifaili
        public void SalvestaFaili(string failinimi)
        {
            using (StreamWriter writer = new StreamWriter(failinimi))
            {
                foreach (var isik in inimesed)
                {
                    // Suuname Console väljundi StringWriter-isse, et püüda Kirjelda() tekst
                    var sw = new System.IO.StringWriter();
                    var oldOut = Console.Out;
                    Console.SetOut(sw);
                    isik.Kirjelda();
                    Console.SetOut(oldOut);
                    writer.WriteLine(sw.ToString().Trim());
                }
            }
            Console.WriteLine($"Nimekiri salvestatud faili: {failinimi}");
        }

        // Harjutus 9: kuvab ainult õpilased
        public void KuvaAinultÕpilased()
        {
            Console.WriteLine("\n--- AINULT ÕPILASED ---");
            foreach (var isik in inimesed)
            {
                if (isik is Õpilane)
                {
                    isik.Kirjelda();
                }
            }

            // Boonus LINQ variant:
            // var õpilased = inimesed.OfType<Õpilane>().ToList();
            // foreach (var õpilane in õpilased) õpilane.Kirjelda();
        }
    }
}
