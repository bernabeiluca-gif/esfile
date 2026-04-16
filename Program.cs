namespace Esercizi_file
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string cartella = "Configurazione";
            if (!Directory.Exists(cartella))
            {
                Directory.CreateDirectory(cartella);
            }

            string percorsofile = Path.Combine(cartella, "impostazioni.log");

            if (!File.Exists(percorsofile))
            {
                File.Create(percorsofile);
            }
            else
            {
                File.Delete(percorsofile);
            }
            string[] lettura=File.ReadAllLines("info_sistema.txt");
            for(int i = 0; i < lettura.Length; i++)
            {
                Console.WriteLine(lettura[i]);
            }
            string utente=lettura[0];
            string sistema=lettura[1];
            string risoluzione=lettura[2];
            string dataora = DateTime.Now.ToString("dd-MM-yyyy/HH:mm:ss");

            using(StreamWriter sw = new StreamWriter(percorsofile))
            {
                sw.WriteLine("SESSIO_START" + dataora);
                sw.WriteLine("UTENTE=>" + utente);
                sw.WriteLine("SISTEMA=>" + sistema);
                sw.WriteLine("RISOLUZIONE=>" +  risoluzione);
                sw.WriteLine("LINGUA=>IT");
                sw.WriteLine("LIVELLO=>ADMIN");
                sw.WriteLine("AUTOSAVE=>ATTIVO");
                sw.WriteLine("--------------------");
                sw.WriteLine("EOF");
            }   
        }
    }
}
