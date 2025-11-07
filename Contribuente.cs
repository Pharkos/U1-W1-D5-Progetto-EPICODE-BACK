using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace U1_W1_D5_Progetto_EPICODE_BACK
{
    public class Contribuente
    {
        public string Nome { get; set; }
        public string Cognome { get; set; }

        public string DataDiNascita { get; set; }

        public string CodiceFiscale { get; set; }

        public string Sesso { get; set; }

        public string ComuneResidenza { get; set; }

        public double RedditoAnnuale { get; set; }

        public double Imposta { get; private set; }


        public Contribuente(string nome, string cognome, string dataDiNascita, string codiceFiscale, string sesso, string comuneResidenza, double redditoAnnuale)
        {

            this.Nome = nome;
            this.Cognome = cognome;
            this.CodiceFiscale = codiceFiscale;
            this.DataDiNascita = dataDiNascita;
            this.Sesso = sesso;
            this.RedditoAnnuale = redditoAnnuale;
            this.ComuneResidenza = comuneResidenza;

        }


        public void CalcolaImposta()
        {


            

            if (RedditoAnnuale <= 15000)
            {
                Imposta = RedditoAnnuale * 0.23;
            }

            else if (RedditoAnnuale <= 28000)
            {
                Imposta = 3.450 + (RedditoAnnuale - 15000) * 0.27;



            }

            else if (RedditoAnnuale <= 55000)
            {

                Imposta = 6.960 + (RedditoAnnuale - 28000) * 0.38;


            }
            else if (RedditoAnnuale <= 75000)
            {
                Imposta = 17.220 + (RedditoAnnuale - 55000) * 0.41;

            }

            else { Imposta = 25.420 + (RedditoAnnuale - 75000) * 0.43; }



            
        }


        public void PrintDetails()
        {
            string testo = $"""
                 
                 CALCOLO DELL'IMPOSTA DA VERSARE

                 Contribuente: {Nome} {Cognome} 
                 Nato Il {DataDiNascita} 
                 Residente in {ComuneResidenza} 
                 Codice Fiscale: {CodiceFiscale} 
                 Reddito Dichiarato: {RedditoAnnuale}  
                 Imposta Da Versare:  {Imposta} €
                """;

            Console.WriteLine(testo);


        }

        


    }
}
