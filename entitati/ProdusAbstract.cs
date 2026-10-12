using System; // foloseste System
using System.Collections.Generic; // foloseste colectii generice
using System.Linq; // foloseste LINQ
using System.Text; // foloseste text encoding
using System.Threading.Tasks; // foloseste sarcini asincrone
using System.IO; // foloseste operatii cu fisiere
using System.Xml; // foloseste documente XML
using System.Xml.Serialization; // foloseste serializare XML

namespace entitati // declara spatiul de nume entitati
{
    public abstract class ProdusAbstract : IPackageable // clasa abstracta ProdusAbstract implementeaza interfata IPackageable
    {
        public int ID { get; set; } // proprietate automata pentru ID
        public string Denumire { get; set; } // proprietate automata pentru Denumire
        public int CodIntern { get; set; } // proprietate automata pentru CodIntern
        public int Pret { get; set; } // proprietate automata pentru Pret
        public string Categorie { get; set; } // proprietate automata pentru Categorie

        public ProdusAbstract(int id, string denumire, int codIntern, int pret, string categorie) // constructor cu parametri
        {
            ID = id; // initializeaza ID
            Denumire = denumire; // initializeaza Denumire
            CodIntern = codIntern; // initializeaza CodIntern
            Pret = pret; // initializeaza Pret
            Categorie = categorie; // initializeaza Categorie
        }
        public ProdusAbstract() // constructor fara parametri (pentru serializare)
        { } // corp gol

        //Metoda de afisare cu abstract // comentariu existent
        public abstract void Afisare1(); // metoda abstracta (trebuie implementata in clasele derivate)

        //Metoda de afisare cu virtual // comentariu existent
        public virtual void Afisare2() // metoda virtuala (poate fi suprascrisa)
        {
            Console.Write(ID + " " + Denumire + " " + CodIntern + " " + Pret + " " + Categorie + " "); // afiseaza atributele separate de spatiu
        }
        public virtual bool canAddToPackage(Pachet pachet) // metoda virtuala pentru verificare adaugare in pachet
        {
            throw new NotImplementedException(); // arunca exceptie ca metoda nu este implementata
        }
    }
}