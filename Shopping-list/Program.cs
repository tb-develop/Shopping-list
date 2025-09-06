namespace Shopping_list
{
    internal class Program
    {

        public class Artikel
        {
            public string Naziv { get; set; }
            public int Kolicina { get; set; }

            public Artikel(string naziv, int kolicina)
            {
                Naziv = naziv;
                Kolicina = kolicina;
            }
        }
        static void Main(string[] args)
        {
            List<Artikel> nakupovalniSeznam = new List<Artikel>();

            Console.WriteLine("Vnos artiklov. Za zaključek vnosa vpišite 'konec'.\n");

            while (true)
            {
                Console.WriteLine("Vnesite naziv artikla ali 'konec' za zaključek. ");
                string imeArtikla = Console.ReadLine();

                if (imeArtikla.Trim().ToLower() == "konec")
                    break;

                Console.WriteLine($"Koliko kosov artikla {imeArtikla}? ");
                int kolicinaArtikla = Convert.ToInt32(Console.ReadLine());

                if (kolicinaArtikla > 0)
                  {
                    Artikel artikel = new Artikel(imeArtikla, kolicinaArtikla);

                    nakupovalniSeznam.Add(artikel);


                    Console.WriteLine($"{imeArtikla}: {kolicinaArtikla}");
                }
                else
                   {
                      Console.WriteLine("Vnesite količino artikla večjo od 0.");
                   }         
            }

            Console.WriteLine("Nakupovalni seznam: ");
            int skupno = 0;

            for (int i = 0; i < nakupovalniSeznam.Count; i++)
            {
                Console.WriteLine($"{nakupovalniSeznam[i].Naziv}: {nakupovalniSeznam[i].Kolicina} kosov");
                skupno += nakupovalniSeznam[i].Kolicina;
            }

            Console.WriteLine($"Skupno število kosov: {skupno}");
        }
    }
}
