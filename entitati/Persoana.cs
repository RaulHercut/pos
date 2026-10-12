using System; // foloseste System
using System.Collections.Generic; // foloseste colectii generice
using System.Linq; // foloseste LINQ
using System.Text; // foloseste text encoding
using System.Threading.Tasks; // foloseste sarcini asincrone

namespace entitati // declara spatiul de nume entitati
{
    public class Persoana // clasa de baza Persoana
    {
        public int ID { get; set; } // proprietate automata pentru ID
        public string Nume { get; set; } // proprietate automata pentru Nume

        public Persoana(int id, string nume) // constructor cu doi parametri: id si nume
        {
            ID = id; // initializeaza proprietatea ID cu valoarea primita
            Nume = nume; // initializeaza proprietatea Nume cu valoarea primita
        }

        public virtual void afisare() // metoda virtuala pentru afisare (poate fi suprascrisa)
        {
            Console.Write(ID + " " + Nume + " "); // afiseaza ID si Nume separate de spatiu
        }
    }
}
