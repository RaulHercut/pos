using System; // foloseste System
using System.Collections; // foloseste colectii non-generice
using System.Collections.Generic; // foloseste colectii generice
using System.Linq; // foloseste LINQ
using System.Security.Claims; // foloseste pentru securitate si claims (nerelevant aici)
using System.Text; // foloseste text encoding
using System.Threading.Tasks; // foloseste sarcini asincrone
using System.IO; // foloseste operatii cu fisiere
using System.Xml; // foloseste documente XML
using System.Xml.Serialization; // foloseste serializare XML

namespace entitati // declara spatiul de nume entitati
{
    public class Produs : ProdusAbstract, IComparable<Produs>, IPackageable // clasa Produs mosteneste ProdusAbstract si implementeaza IComparable si IPackageable
    {
        private int v; // camp privat nefolosit
        private string nume; // camp privat nefolosit
        private string codIntern; // camp privat nefolosit

        [XmlElement("Producatorii")] // atribut XML pentru serializare (numele elementului in XML)
        public string Producator { get; set; } // proprietate automata pentru producator

        public Produs(int id, string denumire, int codIntern, int pret, string categorie, string producator) // constructor cu toti parametrii
            : base(id, denumire, codIntern, pret, categorie) // apeleaza constructorul clasei de baza
        {
            Producator = producator; // initializeaza proprietatea Producator
        }

        public Produs() { } // constructor fara parametri pentru serializare XML


        public override string ToString() // suprascrie metoda ToString
        {
            return ID + " " + Denumire + " " + CodIntern + " " + Pret + " " + Categorie + " " + Producator + " "; // intoarce un string cu toate atributele
        }

        public override void Afisare1() // suprascrie metoda Afisare1 (afisare pe o linie)
        {
            Console.WriteLine(ID + " " + Denumire + " " + CodIntern + " " + Pret + " " + Categorie + " " + Producator); // afiseaza toate atributele
        }

        public override void Afisare2() // suprascrie metoda Afisare2 (afisare mostenita plus producator)
        {
            base.Afisare2(); // apeleaza metoda din clasa de baza ProdusAbstract
            Console.Write(Producator + "\n"); // afiseaza producatorul si trece la linie noua
        }

        public static int cautaProdus(Produs[] v, int n, int codCautat) // metoda statica pentru cautarea unui produs in vector
        {
            int ok = 0; // pp ca produsul nu se afla in lista // initializeaza cu 0 (negasit)
            for (int i = 0; i < n; i++) // parcurge vectorul
                if (codCautat == v[i].ID) // daca ID-ul curent este egal cu codul cautat
                    ok = 1; // am gasit produsul in lista // seteaza 1 (gasit)
            return ok; // intoarce 0 daca nu s-a gasit, 1 daca s-a gasit
        }

        //polimorfism prin suprascrierea operatiilor/metodelor // comentariu existent
        //Operatorul==este un operator static redefinit în clasă. // comentariu existent
        //Implicit, pentru obiecte, compară adresele din memorie (ca și Equals), nu valorile câmpurilor. // comentariu existent
        //Noi îl suprascriem pentru a putea scrie p1 == p2 în loc dep1.Equals(p2), obținând același rezultat, si anume compararea valorilor atributelor. // comentariu existent
        //Important:Când redefiniți ==, trebuie redefinit și !=, altfel compilatorul dă eroare. // comentariu existent

        public override bool Equals(object obj) // suprascrie metoda Equals pentru comparare obiecte
        {
            bool ok = false; // initializeaza rezultatul cu false

            // verificam daca obiectul NU este null si este de tip Produs // comentariu existent
            if (obj is Produs p) // daca obiectul poate fi convertit la Produs
            {
                // comparam campurile ID si CodIntern // comentariu existent
                if (ID == p.ID && CodIntern == p.CodIntern) // compara ID si CodIntern
                    ok = true; // daca sunt egale, seteaza true
            }
            return ok; // intoarce rezultatul
        }

        public static bool operator ==(Produs p1, Produs p2) // suprascrie operatorul egalitate
        {
            if (ReferenceEquals(p1, p2)) return true; // daca sunt aceeasi referinta, sunt egali
            if (p1 is null || p2 is null) return false; // daca unul este null, nu sunt egali
            return p1.ID == p2.ID && p1.CodIntern == p2.CodIntern; // compara ID si CodIntern
        }

        public static bool operator !=(Produs p1, Produs p2) // suprascrie operatorul inegalitate
        {
            return !(p1 == p2); // intoarce negatia operatorului ==
        }


        public int CompareTo(Produs p) // implementeaza metoda din interfata IComparable
        {
            if (p == null) // daca produsul comparat este null
                return 1; // consideram ca orice produs este mai mare decat null // intoarce 1
            return ID.CompareTo(p.ID); // comparam ID-urile pentru a determina ordinea // intoarce -1,0,1
        }

        public override bool canAddToPackage(Pachet pachet) // suprascrie metoda pentru verificare adaugare in pachet
        {
            if (pachet.NumaraProduse() >= 1) // daca pachetul contine deja cel putin un produs
                return false; // nu mai permite adaugarea altui produs
            if (pachet.PretTotal() + this.Pret > pachet.Pret) // daca pretul total dupa adaugare depaseste pretul pachetului
                return false; // nu permite adaugarea
            return true; // altfel, permite adaugarea
        }
        public void save2XML(string fileName) // salveaza obiectul Produs in fisier XML
        {
            XmlSerializer xs = new XmlSerializer(typeof(Produs)); // creeaza serializer pentru tipul Produs
            StreamWriter sw = new StreamWriter(fileName + ".xml"); // creeaza writer pentru fisierul cu numele dat
            xs.Serialize(sw, this); // serializeaza obiectul curent in fisier
            sw.Close(); // inchide writer-ul
        }

        public Produs loadFromXML(string fileName) // incarca un obiect Produs din fisier XML
        {
            XmlSerializer xs = new XmlSerializer(typeof(Produs)); // creeaza serializer pentru tipul Produs
            FileStream fs = new FileStream(fileName + ".xml", FileMode.Open); // deschide fisierul in mod citire
            XmlReader reader = new XmlTextReader(fs); // creeaza un cititor XML pe baza stream-ului
            //deserializare cu crearea de obiect => constructor fara param // comentariu existent
            Produs produs = (Produs)xs.Deserialize(reader); // deserializeaza continutul XML intr-un obiect Produs
            fs.Close(); // inchide stream-ul fisierului
            return produs; // intoarce obiectul deserializat
        }
    }
}