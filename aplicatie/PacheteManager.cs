using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using entitati; 
using System.IO; // pentru operatii cu fisiere
using System.Xml; // pentru lucrul cu XML
using System.Xml.Serialization; // pentru serializare XML

namespace aplicatie // declara spatiul de nume aplicatie
{
    public class PacheteManager // clasa care gestioneaza pachetele
    {
        private List<Pachet> pach = new List<Pachet>(); // lista privata pentru stocare interna
        public List<Pachet> pachete = new List<Pachet>(); // lista publica de pachete
        public int i, nrPack, Id, CodIntern, Pret; // campuri intregi: contor, numar pachete, ID, cod intern, pret
        public string Denumire, Categorie; // campuri string: denumire, categorie

        private ProduseManager pM; // referinta la managerul de produse
        private ServiciiManager sM; // referinta la managerul de servicii

        public PacheteManager(ProduseManager produseManager, ServiciiManager serviciiManager) // constructor cu injectarea dependintelor
        {
            pM = produseManager; // atribuie managerul de produse
            sM = serviciiManager; // atribuie managerul de servicii
        }
        public void CitirePachete() // metoda pentru citirea pachetelor de la tastatura
        {
            Console.WriteLine("\n**********************************************************"); // linie separatoare
            Console.WriteLine("**********************************************************\n"); // linie separatoare
            Console.Write("Cate pachete doriti sa introduceti? -> "); // mesaj pentru numarul de pachete
            nrPack = Convert.ToInt32(Console.ReadLine()); // citeste si converteste la intreg

            for (int i = 0; i < nrPack; i++) // bucla pentru fiecare pachet
            {
                Console.Write("Introduceti ID-ul pachetului: "); // mesaj pentru ID
                Id = Convert.ToInt32(Console.ReadLine()); // citeste ID

                Console.Write("Introduceti denumirea pachetului: "); // mesaj pentru denumire
                Denumire = Console.ReadLine(); // citeste denumire

                Console.Write("Introduceti codul intern al pachetului: "); // mesaj pentru cod intern
                CodIntern = Convert.ToInt32(Console.ReadLine()); // citeste cod intern

                Console.Write("Introduceti pretul pachetului: "); // mesaj pentru pret
                Pret = Convert.ToInt32(Console.ReadLine()); // citeste pret

                Console.Write("Introduceti categoria pachetului: "); // mesaj pentru categorie
                Categorie = Console.ReadLine(); // citeste categorie

                var pachet = new Pachet(Id, Denumire, CodIntern, Pret, Categorie); // creeaza obiect pachet folosind var
                Pachet pK = new Pachet(Id, Denumire, CodIntern, Pret, Categorie); // creeaza alt obiect pachet (duplicat)
                pach.Add(pachet); // adauga in lista privata

                foreach (ProdusAbstract p in pM.elemente) // parcurge produsele din managerul de produse
                {
                    Console.Write("Adaugati produsul " + p.Denumire + " in pachet(Da / Nu)? -> "); // intreaba daca adauga produs
                    string raspuns = Console.ReadLine(); // citeste raspuns

                    if (raspuns == "da" || raspuns == "DA") // daca da (partial case-insensitive)
                    {
                        if (p.canAddToPackage(pK)) // verifica daca produsul poate fi adaugat in pachet
                            pK.Adauga(p); // adauga produsul in pachet
                        else
                            Console.WriteLine("Produsul  " + p.Denumire + " NU a putut fi adaugat!"); // mesaj de eroare
                    }
                }

                foreach (ProdusAbstract s in sM.elemente) // parcurge serviciile din managerul de servicii
                {
                    Console.Write("Adaugati serviciul " + s.Denumire + " in pachet(Da / Nu)? -> "); // intreaba daca adauga serviciu
                    string raspuns2 = Console.ReadLine(); // citeste raspuns
                    if (raspuns2 == "da" || raspuns2 == "DA" || raspuns2 == "DA" || raspuns2 == "dA") // verificari redundante
                    {
                        if (s.canAddToPackage(pK)) // verifica daca serviciul poate fi adaugat
                            pK.Adauga(s); // adauga serviciul in pachet
                        else
                            Console.WriteLine("Produsul  " + s.Denumire + " NU a putut fi adaugat!"); // mesaj de eroare
                    }
                }
                pachete.Add(pK); // adauga pachetul in lista publica
            }
        }
        public void AfisarePachete() // metoda pentru afisarea tuturor pachetelor
        {
            Console.WriteLine("\n**********************************************************"); // separator
            Console.WriteLine("********************* Pachetele sunt *********************\n"); // antet
            foreach (Pachet pK in pachete) // parcurge pachetele
            {
                pK.Afisare1(); // apeleaza metoda de afisare pe fiecare pachet
            }
        }
        public void AfisarePacheteSortate() // metoda pentru afisarea pachetelor sortate
        {
            pachete.Sort(); // sorteaza pachetele (dupa presupunere IComparable)
            Console.WriteLine("Pachetele sortate dupa pret sunt: "); // mesaj
            foreach (Pachet pK in pachete) // parcurge pachetele sortate
            {
                pK.Afisare1(); // afiseaza fiecare
            }
            Console.Write("\n**********************************************************"); // separator
            Console.WriteLine("\n**********************************************************\n"); // separator
        }


        public List<ProdusAbstract> elem = new List<ProdusAbstract>(); // lista de produse abstracte (nefolosita? atentie conflict cu elemente)
        public void CitireaPachetelorDinFisier() // metoda pentru citirea pachetelor din fisier XML
        {
            XmlDocument doc = new XmlDocument(); // creeaza obiect document XML
            doc.Load("Pachet.xml"); // incarca fisierul XML

            XmlNodeList lista = doc.SelectNodes("/Pachete/Pachet"); // selecteaza toate nodurile Pachet sub radacina Pachete

            foreach (XmlNode node in lista) // parcurge fiecare nod pachet
            {
                Id = Convert.ToInt32(node["id"].InnerText); // preia ID din XML
                Denumire = node["denumire"].InnerText; // preia denumirea
                CodIntern = Convert.ToInt32(node["codIntern"].InnerText); // preia codul intern
                Pret = Convert.ToInt32(node["pret"].InnerText); // preia pretul
                Categorie = node["categorie"].InnerText; // preia categoria
                elemente.Add(new Pachet(Id, Denumire, CodIntern, Pret, Categorie)); // adauga noul pachet in lista elemente
            }
        }

        //**INTEROGARI LINQ = un limbaj ca sql ** 
        public void interogare1() // interogare LINQ: obtine pachetele din categoria "Promotional"
        {
            IEnumerable<ProdusAbstract> rezultat1 = // rezultatul interogarii
                from elem in elemente // sursa colectie
                where elem.Categorie == "Promotional" // conditie de filtrare
                orderby elem.Denumire // sortare dupa denumire
                select elem; // selecteaza fiecare element

            Console.WriteLine("Pachetele din categoria Promotional extrase: \n"); // antet iesire
            foreach (ProdusAbstract elem in rezultat1) // parcurge rezultatele
            {
                Console.WriteLine(elem.ToString()); // afiseaza fiecare pachet
            }
        }
        public void interogare2() // interogare LINQ: obtine pachetele cu pret <= 500
        {
            IEnumerable<ProdusAbstract> rezultat2 = // rezultatul interogarii
                from elem in elemente // sursa colectie
                where elem.Pret <= 500 // filtrare dupa pret
                orderby elem.Categorie // sortare dupa categorie
                select elem; // selecteaza fiecare element

            Console.Write("\n**********************************************************"); // separator
            Console.WriteLine("\n**********************************************************\n"); // separator
            Console.WriteLine("Pachetele extrase cu pret <= 500: \n"); // antet
            foreach (ProdusAbstract elem in rezultat2) // parcurge
            {
                Console.WriteLine(elem.ToString()); // afiseaza
            }
        }

        //pachete grupate 
        public void interogare3() // interogare LINQ: grupeaza pachetele dupa categorie
        {
            var interogare_linq = // interogare folosind var
                from elem in elemente // sursa
                orderby elem.Categorie // ordoneaza dupa categorie inainte de grupare
                group elem by elem.Categorie into gr // grupeaza dupa categorie
                select gr; // selecteaza fiecare grup

            Console.Write("\n**********************************************************"); // separator
            Console.WriteLine("\n**********************************************************\n"); // separator
            foreach (var gr in interogare_linq) // parcurge grupurile
            {
                Console.WriteLine("Categoria " + gr.Key + ": "); // afiseaza numele categoriei
                foreach (ProdusAbstract elem in gr) // parcurge elementele din grup
                {
                    Console.WriteLine(); // linie goala
                    Console.WriteLine(elem.ToString()); // afiseaza elementul
                }
            }
        }
        public List<Pachet> GetPachete() // getter pentru lista privata pach
        {
            return pach; // intoarce lista privata
        }

        // ***************** FISIERE ********************* 

        //*****FISIERE***** 
        public List<ProdusAbstract> elemente = new List<ProdusAbstract>(); // lista publica pentru pachetele incarcate din XML (conflict cu elem de mai sus)

        public void AfisareaPentruList() // metoda pentru afisarea pachetelor citite din fisier
        {
            Console.WriteLine("\n**********************************************************"); // separator
            Console.WriteLine("************ Pachetele citite din fisier sunt: ***********\n"); // antet

            foreach (ProdusAbstract p in elemente) // parcurge lista elemente
            {
                p.Afisare2(); // apeleaza metoda de afisare (diferita de Afisare1)
            }
        }
    }
}