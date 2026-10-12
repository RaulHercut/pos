using System; // foloseste namespace-ul System
using System.Collections.Generic; // foloseste colectii generice
using System.Linq; // foloseste LINQ
using System.Text; // foloseste text encoding
using System.Threading.Tasks; // foloseste sarcini asincrone

namespace entitati // declara spatiul de nume entitati
{
    public class Client : Persoana // clasa Client mosteneste clasa Persoana
    {
        public int Varsta { get; set; } // proprietate automata pentru varsta

        public Client(int ID, string Nume, int varsta) // constructor cu trei parametri: ID, Nume, varsta
            : base(ID, Nume) // apeleaza constructorul clasei de baza Persoana
        {
            Varsta = varsta; // initializeaza proprietatea Varsta cu valoarea primita
        }
        public override void afisare() // suprascrie metoda afisare din clasa de baza
        {
            base.afisare(); // apeleaza metoda afisare din clasa de baza Persoana
            Console.WriteLine(" " + Varsta); // afiseaza varsta precedata de un spatiu
        }
    }
}