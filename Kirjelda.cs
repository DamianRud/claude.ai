using System.IO;
using System.Numerics;
using static OOP_Rud.Enum;
using static OOP_Rud.ITööline;

namespace OOP_Rud
{
    public class Program
    {
        public static void Main(string[] args)
        {

            Isik inimene1 = new Isik();
            inimene1.Nimi = "Mati";
            inimene1.Sünniaasta = 2009;

            inimene1.Tervita(); // Väljund: Tere! Mina olen Mati...


            Õpetaja õpetaja1 = new Õpetaja();
            õpetaja1.Nimi = "Eve";
            õpetaja1.Sünniaasta = 1980;
            õpetaja1.Aine = "Matemaatika";



            õpetaja1.Õpeta();


            Console.WriteLine("---Õpilase andmed---");
            // 2. loome Õpilase objekti
            Õpilane õpilane1 = new Õpilane();
            //päritud Isik klassist
            õpilane1.Nimi = "Markus";
            õpilane1.Sünniaasta = 2008;
            //spetrsiifilised õpilane klassile
            õpilane1.Kool = "Kutseharridus";



            Console.WriteLine("=====DIREKTOR=====");
            Õpetaja2 opetaja = new Õpetaja2("Jaan Tamm", 1200.0);
            Direktor director = new Direktor("Mari Maasikas", 2000.0, 500.0);

            Console.WriteLine($"Õpetaja: {opetaja.Nimi} - Palk: {opetaja.CalculatorPalk()}");
            Console.WriteLine($"Direktor: {director.Nimi} - Palk: {director.CalculatorPalk()}");

            Console.ReadKey();




            Console.WriteLine("=====ÕPELASED======");
            Õpilane heaOpilane = new Õpilane();
            heaOpilane.Nimi = "Daniil";
            heaOpilane.KeskmineHinne = 4.0;
            heaOpilane.puudumised = 10;
            heaOpilane.KasOnsotsTõend = true;




            Õpilane pahaOpilane = new Õpilane();
            pahaOpilane.Nimi = "Artjom";
            pahaOpilane.KeskmineHinne = 3.8;
            pahaOpilane.puudumised = 35;
            pahaOpilane.KasOnsotsTõend = true;

            Console.WriteLine($"{heaOpilane.Nimi}  toetus: {heaOpilane.ArvutaPalk()} EUR");
            Console.WriteLine($"{pahaOpilane.Nimi} toetus: {pahaOpilane.ArvutaPalk()} EUR");

            Console.ReadKey();


            List<ITööline> palgasaajad = new List<ITööline>();


            Õpilane mati = new Õpilane();
            mati.Nimi = "Mati";
            mati.KeskmineHinne = 4.0;



            Õpilane kadi = new Õpilane { Nimi = "Kadi", Klass = 11, Kool = "Kutsehariduskeskus", KeskmineHinne = 4.0 };
            Õpilane jüri = new Õpilane { Nimi = "jüri", Klass = 12, Kool = "Kutsehariduskeskus", KeskmineHinne = 4.4 };


            Õpilane olga = new Õpilane("olga", "TTHK", 9, 2006);

            Õpetaja peeter = new Õpetaja { Nimi = "Peeter", Aine = "C#", Tunnitasu = 25, Tunnidkuus = 60 };
            Õpetaja Anna = new Õpetaja { Nimi = "Anna", Aine = "Python", Tunnitasu = 25, Tunnidkuus = 60 };




            palgasaajad.AddRange(new ITööline[] { mati, kadi, jüri, Anna, peeter });

            //2.variant täitmine tsükli abil
            Random rnd = new Random();
            string[] nimed = { "Maria", "Kati", "Juhan", "Anna", "Siim" };
            for (int i = 0; i < nimed.Length; i++)
            {
                Õpilane õpilane = new Õpilane
                {
                    Nimi = nimed[rnd.Next(nimed.Length)],
                    Klass = rnd.Next(1, 13),
                    Kool = "THK",
                    KeskmineHinne = rnd.NextDouble() * 5,
                    puudumised = rnd.Next(0, 350),
                    KasOnsotsTõend = rnd.Next(0, 2) == 1
                };
                palgasaajad.Add(õpilane);
            }

            Console.WriteLine("--- Väljamaksed ---");

            foreach (ITööline tooline in palgasaajad)
            {

                Isik isik = tooline as Isik;
                Console.WriteLine($"{tooline.ArvutaPalk()} eurot. {isik?.Nimi}le");
            }

            Console.ReadLine();

            Üliõpilane üliõpilane = new Üliõpilane { Nimi = "Oleg", Eriala = "IT osakond", Staatus = Õppevorm.Päevane };
            //Üliõpilane.Kirjelda();
            //minuKool.lisaInimene(Üliõpilane);
            {
                Koolihaldus kool = new Koolihaldus();



                kool.LisaInimene(new Õpetaja("Kati", 1980));
                kool.LisaInimene(new Õpilane("Mati", "THK", 10, 2005));
                kool.LisaInimene(new Õpilane("Mari", "THK", 9, 2005));

                kool.KuvaKõik();


                kool.Otsi("Ma");


                kool.Otsi(2005);

                Console.ReadLine();
            }
            Console.Write("Sisesta nimi: ");
            string nimi = Console.ReadLine();

            Console.Write("Sisesta aine: ");
            string aine = Console.ReadLine();

            Console.Write("Sisesta tunnitasu: ");
            double tunnitasu = double.Parse(Console.ReadLine());

            //Õpetaja õpetaja = new Õpetaja(nimi, aine, tunnitasu);

            // opetaja.KuvaInfo();

            {
                Koolihaldus kool = new Koolihaldus();

                kool.LisaInimene(new Õpetaja("Kati", 1980));
                kool.LisaInimene(new Õpilane("Mati", "THK", 10, 2005));

                List<Isik> uuedInimesed = new List<Isik>
                {
                    new Õpilane("Karl", "THK", 11, 2004),
                    new Õpetaja("Eve", 1975)
                };

                //kool.LisaInimene(uuedInimesed);

                kool.KuvaKõik();
            }
            {
                try
                {
                    Console.Write("Sisesta nimi: ");
                    string Nimi = Console.ReadLine();

                    Console.Write("Sisesta sünniaasta: ");
                    int aasta = int.Parse(Console.ReadLine());

                    Isik isik = new Isik
                    {
                        Nimi = nimi,
                        Sünniaasta = aasta
                    };

                    // Console.WriteLine(isik.Kirjelda());
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Viga: " + ex.Message);
                }
                catch (Exception)
                {
                    Console.WriteLine("Midagi läks valesti andmete sisestamisel!");
                }



                Koolihaldus kool2 = new Koolihaldus();

                // 🔹 Üliõpilane
                Üliõpilane üliõpilane2 = new Üliõpilane
                {
                    Nimi = "Mati",
                    Klass = 2,
                    Õppevorm = "päevane",
                    Eriala = "Programmeerimine"
                };

                // 🔹 Direktor
                Direktor direktor = new Direktor("Kask", 2000, 800);

                // 🔹 Õpetaja
                Õpetaja2 õpetaja = new Õpetaja2("Jaan", 1500);

                // lisame inimesed
                kool2.LisaInimene(üliõpilane2);
                kool2.LisaInimene(direktor);
                kool2.LisaInimene(õpetaja);

                Console.WriteLine("=== Kirjeldused ===");

                üliõpilane2.Kirjelda();
                direktor.Kirjelda();
                õpetaja.Kirjelda();

                Console.WriteLine("\n=== Otsing ===");
                kool2.Otsi("Mati");

                Console.WriteLine("\n=== Direktori palk ===");
                Console.WriteLine(direktor.CalculatorPalk());
            }

            // ============================================================
            // HARJUTUS 5: Õpetaja loomine uue konstruktoriga (nimi, aine, tunnitasu)
            // ============================================================
            Console.WriteLine("\n=== HARJUTUS 5: Õpetaja uue konstruktoriga ===");
            Console.Write("Sisesta õpetaja nimi: ");
            string h5Nimi = Console.ReadLine();
            Console.Write("Sisesta õpetatav aine: ");
            string h5Aine = Console.ReadLine();
            Console.Write("Sisesta tunnitasu: ");
            int h5Tunnitasu = int.Parse(Console.ReadLine());

            Õpetaja uusÕpetaja = new Õpetaja(h5Nimi, h5Aine, h5Tunnitasu);
            uusÕpetaja.Kirjelda();

            // ============================================================
            // HARJUTUS 6: LisaInimene – lisab terve listi korraga (.AddRange)
            // ============================================================
            Console.WriteLine("\n=== HARJUTUS 6: LisaInimene massiiviga ===");
            {
                Koolihaldus kool6 = new Koolihaldus();
                kool6.LisaInimene(new Õpetaja("Peeter", 1970));

                List<Isik> lisaNimekiri = new List<Isik>
                {
                    new Õpilane("Karl", "THK", 11, 2004),
                    new Õpilane("Liisa", "THK", 10, 2005),
                    new Õpetaja("Eve", 1975)
                };

                kool6.LisaInimene(lisaNimekiri); // Harjutus 6 meetod
                kool6.KuvaKõik();
            }

            // ============================================================
            // HARJUTUS 7: Salvestamine faili
            // ============================================================
            Console.WriteLine("\n=== HARJUTUS 7: Salvestame nimekirja faili ===");
            {
                Koolihaldus kool7 = new Koolihaldus();
                kool7.LisaInimene(new Õpetaja("Kati", 1980));
                kool7.LisaInimene(new Õpilane("Mati", "THK", 10, 2005));
                kool7.LisaInimene(new Õpilane("Mari", "THK", 9, 2006));
                kool7.SalvestaFaili("kool.txt");
            }

            // ============================================================
            // HARJUTUS 8: Vigane sünniaasta – ArgumentException + try-catch
            // ============================================================
            Console.WriteLine("\n=== HARJUTUS 8: Vanuse kontroll ja Exception Handling ===");
            try
            {
                Console.Write("Sisesta nimi: ");
                string h8Nimi = Console.ReadLine();
                Console.Write("Sisesta sünniaasta (proovi vigast, nt 1800 või 2099): ");
                int h8Aasta = int.Parse(Console.ReadLine());

                Isik h8Isik = new Isik(h8Nimi);
                h8Isik.Sünniaasta = h8Aasta; // Viskab ArgumentException kui vigane
                Console.WriteLine($"Isik loodud: {h8Isik.Nimi}, vanus: {h8Isik.Vanus}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Viga andmete sisestamisel: " + ex.Message);
            }
            catch (Exception)
            {
                Console.WriteLine("Midagi läks valesti!");
            }

            // ============================================================
            // HARJUTUS 9: Filtreerimine – kuva ainult õpilased
            // ============================================================
            Console.WriteLine("\n=== HARJUTUS 9: Ainult õpilased ===");
            {
                Koolihaldus kool9 = new Koolihaldus();
                kool9.LisaInimene(new Õpetaja("Anna", 1972));
                kool9.LisaInimene(new Õpilane("Siim", "THK", 11, 2004));
                kool9.LisaInimene(new Õpilane("Kati", "THK", 10, 2005));
                kool9.LisaInimene(new Õpetaja("Jüri", 1968));
                kool9.KuvaAinultÕpilased();
            }

            // ============================================================
            // HARJUTUS 10: Klass "Kursus" – seosed objektide vahel
            // ============================================================
            Console.WriteLine("\n=== HARJUTUS 10: Kursus ja vastutav õpetaja ===");
            {
                Õpetaja vastutav = new Õpetaja("Maria Lepik", "Programmeerimine", 30);
                Kursus kursus = new Kursus
                {
                    Nimi = "C# põhikursus",
                    VastutavÕpetaja = vastutav
                };
                kursus.KuvaInfo();
            }

            Console.ReadLine();
        }
    }
}
