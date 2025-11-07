using U1_W1_D5_Progetto_EPICODE_BACK; 


class Program
{





    static void Main()


    {

        Console.OutputEncoding = System.Text.Encoding.UTF8;



        Console.Write("Inserisci Il Tuo Nome: ");

        string nome = Console.ReadLine();

        Console.Write("Inserisci Il Tuo Cognome: ");

        string cognome = Console.ReadLine();

        Console.Write("Inserisci La Tua Data Di Nascita': ");

        string dataDiNascita = Console.ReadLine();

        Console.Write("Inserisci La Citta di Residenza: ");

        string comuneResidenza = Console.ReadLine();

        Console.Write("Inserisci Il Tuo Codice Fiscale: ");

        string codiceFiscale = Console.ReadLine();

        Console.Write("Inserisci Il Genere (M/F): ");

        string sesso = Console.ReadLine();

        Console.Write("Inserisci Il Tuo Reddito Annuale: ");

        double redditoAnnuale = Convert.ToDouble(Console.ReadLine());


        Contribuente contribuente1 = new Contribuente(nome , cognome , dataDiNascita , codiceFiscale , sesso, comuneResidenza, redditoAnnuale);


        contribuente1.CalcolaImposta();

        contribuente1.PrintDetails();



    }
}