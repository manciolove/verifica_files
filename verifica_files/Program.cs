namespace verifica_files
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // esercizio A
            string[] ruote = { "Bari", "Cagliari", "Firenze",
                "Genova", "Milano", "Napoli",
                "Palermo", "Roma", "Torino",
                "Venezia ", "Nazionale" 
            };

            using (StreamWriter aw = new StreamWriter("estrazioni.csv"))
            {
                Random rnd = new Random();
                aw.WriteLine("ruota, n1, n2, n3, n4, n5");
                foreach (string s in ruote)
                {
                    Console.WriteLine(s);
                    Console.Write("");


                    for (int i = 0; i < ruote.Length; i++)
                    {
                        Console.Write("");
                        Console.Write(rnd.Next(1,91));
                        Console.WriteLine("");
                    }
                }
                aw.WriteLine();
            }

            // esercizio B


            // esercizio C
            using (StreamWriter sw = new StreamWriter("messaggi_sospetti.csv"))
            using (StreamReader sr = new StreamReader("messaggi.csv"))
            {
                string riga = sr.ReadLine();
                while (riga != null)
                {
                    if (riga.Contains("Vinci") || riga.Contains("Offerta") || riga.Contains("Compra"))
                    {
                        if (true)
                        {
                            sw.WriteLine(riga);
                        }
                    }
                    riga = sr.ReadLine();
                }
            }
        }
    }
}
