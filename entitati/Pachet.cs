using System; // foloseste System
using System.Collections.Generic; // foloseste colectii generice
using System.IO; // foloseste operatii cu fisiere
using System.Linq; // foloseste LINQ
using System.Text; // foloseste text encoding
using System.Threading.Tasks; // foloseste sarcini asincrone
using System.Xml.Serialization; // foloseste serializare XML
using System.Xml; // foloseste documente XML

namespace entitati // declara spatiul de nume entitati
{
    public class Pachet : ProdusAbstract, IComparable<Pachet> // clasa Pachet mosteneste ProdusAbstract si implementeaza IComparable
    {
        public List<IPackageable> elem_pachet = new List<IPackageable>(); // lista de elemente care pot fi impachetate (produse sau servicii)
        public Pachet(int id, string denumire, int codIntern, int pret, string categorie) // constructor cu parametri
            : base(id, denumire, codIntern, pret, categorie) // partea mostenita de la clasa de baza // apeleaza constructorul clasei de baza
        {
            // corpul constructorului - gol
        }

        public void Adauga(IPackageable el) // metoda pentru a adauga un element in pachet
        {
            elem_pachet.Add(el); // adauga elementul in lista
        }

        public override void Afisare1() // suprascrie metoda de afisare 1 (fara mostenire completa)
        {
            Console.WriteLine(ID + " " + Denumire + " " + CodIntern + " " + Pret + " " + Categorie); // afiseaza atributele pachetului
            Console.WriteLine("Pretul total este: " + PretTotal()); // afiseaza pretul total al pachetului
        }
        public override void Afisare2() // suprascrie metoda de afisare 2 (afisare mostenita)
        {
            base.Afisare2(); // apeleaza metoda din clasa de baza ProdusAbstract
            Console.WriteLine(); // afiseaza o linie goala
        }
        public override bool canAddToPackage(Pachet pachet) // suprascrie metoda de verificare adaugare in pachet
        {
            return true; // un pachet poate fi adaugat in alt pachet (mereu true)
        }

        public int NumaraProduse() // metoda care numara cate produse (nu servicii) sunt in pachet
        {
            int k = 0; // contor initializat cu 0
            foreach (IPackageable el in elem_pachet) // parcurge fiecare element din pachet
                if (el is Produs) // daca elementul este un produs (nu serviciu)
                    k++; // incrementeaza contorul
            return k; // intoarce numarul de produse
        }
        public int PretTotal() // calculeaza pretul total al pachetului
        {
            int total = 0; // total initial 0
            foreach (ProdusAbstract item in elem_pachet) // parcurge elementele (trateaza ca ProdusAbstract)
            {
                total += item.Pret; // aduna pretul fiecarui element
            }
            return total; // intoarce suma totala
        }

        public override string ToString() // suprascrie metoda ToString
        {
            return ID + " " + Denumire + " " + CodIntern + " " + Pret + " " + " " + Categorie + " "; // intoarce un string cu atributele
        }

        public int CompareTo(Pachet pK) // implementeaza metoda din interfata IComparable pentru comparare pachete
        {
            if (this == null) // daca pachetul curent este null
                return 1; // intoarce 1 (considera ca e mai mare)
            return this.PretTotal().CompareTo(pK.PretTotal()); // compara preturile totale ale celor doua pachete
        }

        public void save2XML(string fileName) // metoda pentru salvare in fisier XML (serializare)
        {
            XmlSerializer xs = new XmlSerializer(typeof(Produs)); // creeaza serializer pentru tipul Produs
            StreamWriter sw = new StreamWriter(fileName + ".xml"); // creeaza writer pentru fisierul cu numele dat + extensia .xml
            xs.Serialize(sw, this); // serializeaza obiectul curent (Pachet) in fisier
            sw.Close(); // inchide stream-ul
        }

        public Produs loadFromXML(string fileName) // metoda pentru incarcare din fisier XML (deserializare)
        {
            XmlSerializer xs = new XmlSerializer(typeof(Produs)); // creeaza serializer pentru tipul Produs
            FileStream fs = new FileStream(fileName + ".xml", FileMode.Open); // deschide fisierul in mod citire
            XmlReader reader = new XmlTextReader(fs); // creeaza un cititor XML bazat pe stream
            //deserializare cu crearea de obiect => constructor fara param // comentariu existent
            Produs produs = (Produs)xs.Deserialize(reader); // deserializeaza continutul XML intr-un obiect Produs
            fs.Close(); // inchide stream-ul fisierului
            return produs; // intoarce obiectul deserializat
        }
    }
}