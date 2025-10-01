using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RekenmachineOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string sTekst = "Programma is gestart!";
            Console.WriteLine(sTekst);
            Console.WriteLine("\n"); // \n betekent New Line
            RekenFuncties rkEngine = new RekenFuncties();
            Console.WriteLine("Wilt u een rekenkundige bewerking uitvoeren op 2 getallen (y/n) \n");
            string sKeuze = Console.ReadLine();
            while (sKeuze == "y")
            {
                // Vragen welke bewerking en aanroepen van de juiste methode
                Console.WriteLine("Welke bewerking wilt u uitvoeren op de twee getallen?");
                Console.WriteLine("Optellen type +");
                Console.WriteLine("Aftrekken type -");
                Console.WriteLine("Vermenigvuldigen type *");
                Console.WriteLine("Delen type /");
                Console.WriteLine("Worteltrekken type v");
                Console.WriteLine("Inverse type i");
                Console.Write("Keuze: ");
                string sGekozenBewerking = Console.ReadLine();
                rkEngine.playBeeps(3);

                try
                {
                    switch (sGekozenBewerking)
                    {
                        case "+":
                            // Inlezen en parsen waarden
                            Console.Write("Voer het eerste getal in: ");
                            string sEersteGetal = Console.ReadLine();
                            int iEersteGetal = Int32.Parse(sEersteGetal);

                            Console.Write("Voer het tweede getal in: ");
                            string sTweedeGetal = Console.ReadLine();
                            int iTweedeGetal = Int32.Parse(sTweedeGetal);

                            int iResultaat = rkEngine.add(iEersteGetal, iTweedeGetal);
                            Console.WriteLine("Het resultaat van de bewerking is: " + iResultaat);
                            rkEngine.playBeeps(3);
                            break;

                        case "-":
                            // Inlezen en parsen waarden
                            Console.Write("Voer het eerste getal in: ");
                            sEersteGetal = Console.ReadLine();
                            iEersteGetal = Int32.Parse(sEersteGetal);

                            Console.Write("Voer het tweede getal in: ");
                            sTweedeGetal = Console.ReadLine();
                            iTweedeGetal = Int32.Parse(sTweedeGetal);

                            iResultaat = rkEngine.subtract(iEersteGetal, iTweedeGetal);
                            Console.WriteLine("Het resultaat van de bewerking is: " + iResultaat);
                            rkEngine.playBeeps(3);
                            break;

                        case "v":
                            // Inlezen en parsen waarden
                            Console.Write("Voer het getal in: ");
                            string sGetal = Console.ReadLine();
                            int iGetal = Int32.Parse(sGetal);

                            double dResultaat = rkEngine.squareRoot(iGetal);
                            Console.WriteLine("Het resultaat van de worteltrekking is: " + dResultaat);
                            rkEngine.playBeeps(3);
                            break;

                        case "i":
                            // Inlezen en parsen waarden
                            Console.Write("Voer het getal in: ");
                            sGetal = Console.ReadLine();
                            iGetal = Int32.Parse(sGetal);
                            dResultaat = rkEngine.inverse(iGetal);
                            Console.WriteLine("Het resultaat van de inverse is: " + dResultaat);
                            rkEngine.playBeeps(3);
                            break;

                        default:
                            rkEngine.playBeeps(3);
                            Console.WriteLine("Ongeldige keuze");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Onjuiste invoer! " + ex.Message);
                    rkEngine.playBeeps(3);
                }

                Console.WriteLine("Wilt u nog een bewerking uitvoeren op 2 getallen (y/n) \n");
                sKeuze = Console.ReadLine();
                rkEngine.playBeeps(3);
            }

            Console.WriteLine("Programma is gestopt!");
            Console.ReadKey();
            rkEngine.playBeeps(3);
        }
    }
}
