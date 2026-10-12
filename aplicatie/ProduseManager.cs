using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using entitati;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace aplicatie
{
    // Clasa responsabila pentru gestionarea produselor (citire manuala, citire din XML, cautare, sortare si interogari LINQ)
    public class ProduseManager
    {
        public int i, j, nProd, ID, CodIntern, Pret; // Variabile publice pentru iteratii, numar de produse si proprietatile numerice
        public string DenumireProd, Producator, Categorie; // Variabile publice pentru stocarea temporara a detaliilor textuale
        //public Produs pc = new Produs(123, "", 0, 0, "", "");

        public Produs[] vp = new Produs[10]; // Vector cu o dimensiune fixa de 10 elemente pentru stocarea produselor
        private List<Produs> prd = new List<Produs>(); // Lista privata pentru stocarea dinamica a produselor adaugate de la tastatura

        // Metoda pentru citirea manuala de la tastatura a detaliilor produselor si adaugarea lor in vector/lista
        public void CitireProduse()
        {
            Console.Write("Cate produse? -> ");
            nProd = Convert.ToInt32(Console.ReadLine()); // Preluam numarul de produse dorit de utilizator
            j = 0; // Initializam contorul pentru produsele unice adaugate cu succes
            for (i = 0; i < nProd; i++) // Parcurgem o bucla pentru a citi datele fiecarui produs
            {
                Console.Write("\nCod produs: ");
                ID = Convert.ToInt32(Console.ReadLine()); // Citire ID produs

                /*Varianta equals
                Produs pc = new Produs(ID, "", 0, "");
                int ok = 0;
                for (int k = 0; k < j; k++)
                {
                    if (vp[k].Equals(pc))
                    {
                        ok = 1;
                    }
                    if(ok == 1)
                    {
                        Console.WriteLine("Acest id exista deja");
                        i--;
                        continue;
                    }
                }
                */


                /*Varianta cu ==
                Produs pc = new Produs(ID, "", 0, "");
                int ok = 0;
                for (int k = 0; k < j; k++)
                {
                    if (vp[k] == pc)
                    {
                        ok = 1;
                    }
                    if(ok == 1)
                    {
                        Console.WriteLine("Acest id exista deja");
                        i--;
                        continue;
                    }
                }
                */

                //Varianta cu functia cautaProdus
                if (Produs.cautaProdus(vp, j, ID) == 1) // Verificam folosind metoda statica daca ID-ul introdus exista deja in vector
                {
                    Console.WriteLine("Acest id exista deja"); // Afisam mesaj de eroare
                    i--; // Decrementam iteratorul pentru a repeta pasul curent
                    continue; // Sarim la urmatoarea iteratie
                }

                /*if (Produs.cautaProdus(vp, nProd, ID) == 1)
                    continue;

                */

                Console.Write("Denumire produs: ");
                DenumireProd = Console.ReadLine(); // Citire denumire

                Console.Write("Codul intern al produsului: ");
                CodIntern = Convert.ToInt32(Console.ReadLine()); // Citire cod intern

                Console.Write("Pretul produsului: ");
                Pret = Convert.ToInt32(Console.ReadLine()); // Citire pret

                Console.Write("Categoria produsului: ");
                Categorie = Console.ReadLine(); // Citire categorie

                Console.Write("Producator produs: ");
                Producator = Console.ReadLine(); // Citire producator

                var pro = new Produs(ID, DenumireProd, CodIntern, Pret, Categorie, Producator); // Cream instanta produsului cu datele preluate
                vp[j] = new Produs(ID, DenumireProd, CodIntern, Pret, Categorie, Producator); // Adaugam produsul nou pe prima pozitie disponibila (j)
                j++; //cate produse cu cod diferit au fost adaugate
                prd.Add(pro); // Adaugam produsul si in lista dinamica prd
            }
        }

        // Metoda pentru afisarea in consola a tuturor produselor salvate in vectorul vp
        public void AfisareaTuturorProduselor()
        {
            //Console.WriteLine("*****Produsele sunt:*****");
            for (i = 0; i < j; i++) // Iteram strict pana la numarul de produse efectiv adaugate (j)
                vp[i].Afisare2(); // Apelam metoda de afisare specifica elementului curent
        }

        // Metoda care verifica daca un anumit obiect de tip Produs exista deja in vector
        // cautare dupa obiect
        public bool Contine(Produs p)
        {
            bool ok = false; // Initializam flag-ul cu false (presupunem ca nu exista)
            for (int i = 0; i < j; i++) // Iteram prin vectorul de produse introduse
                if (vp[i] == p)   // folosim operatorul ==
                    ok = true; // Daca gasim o potrivire, schimbam flag-ul

            return ok; // Returnam rezultatul cautarii
        }


        // Metoda care verifica daca un produs exista in vector bazandu-se strict pe denumire
        // cautare dupa nume
        public bool Contine(string serviciuCautat)
        {
            bool ok = false; // Flag pentru existenta
            for (int i = 0; i < j; i++) // Iteram prin produse
                if (vp[i].Denumire == serviciuCautat) // Comparam denumirea elementului cu textul cautat
                    ok = true; // Marcam daca am gasit potrivire

            return ok; // Returnam rezultatul
        }

        // Metoda care cauta si extrage intr-un array nou toate produsele care au o anumita denumire
        // cautare dupa nume (returneaza TOATE)
        public Produs[] Contine2(string numeProdus)
        {

            int k = 0; // Contor folosit pentru a numara cate potriviri avem

            for (int i = 0; i < j; i++) // Prima iteratie: aflam doar de cate ori apare numele
                if (vp[i].Denumire == numeProdus)
                {
                    k++; // Incrementam de fiecare data cand gasim denumirea
                }

            Produs[] rezultate = new Produs[k]; // Alocam dinamic un vector nou, exact de dimensiunea necesara
            k = 0; // Resetam contorul pentru a-l folosi ca index de introducere in noul vector
            for (int i = 0; i < j; i++) // A doua iteratie: adaugam efectiv elementele gasite in noul vector
                if (vp[i].Denumire == numeProdus) // Conditia de potrivire
                {
                    rezultate[k] = vp[i]; // Atribuim elementul in vectorul de rezultate
                    k++; // Trecem la urmatoarea pozitie disponibila
                }
            return rezultate; // Returnam vectorul cu toate potrivirile
        }

        // Metoda care aplica sortarea pe elementele vectorului
        public void Sorteaza()
        {
            Array.Sort(vp, 0, j); //sorteaza doar elementele din vector care au fost adaugate (de la 0 la j)
        }

        //*****FISIERE*****
        public List<ProdusAbstract> elemente = new List<ProdusAbstract>(); //elemente in loc de vp

        // Metoda care incarca documentul XML si extrage produsele in lista 'elemente'
        public void CitireaDinFisier()
        {
            XmlDocument doc = new XmlDocument(); // Instantiem obiectul de lucru cu XML
            doc.Load("Produse.xml"); // Incarcam fisierul in memorie
            //pentru a nu se scrie calea completa, fac click dreapta pe fisierul XML din solutie, apoi Properties -> Copy to Output Directory -> Copy always
            XmlNodeList lista = doc.SelectNodes("/Produse/Produs"); // Cautam si stocam toate nodurile Produs
            //Produse si Produs sunt numele nodurilor din fisierul XML
            foreach (XmlNode node in lista) // Parcurgem lista de noduri rezultata din XML
            {
                ID = Convert.ToInt32(node["id"].InnerText); // Extragem si convertim ID-ul
                DenumireProd = node["denumire"].InnerText; // Extragem denumirea produsului
                CodIntern = Convert.ToInt32(node["codIntern"].InnerText); // Extragem si convertim codul intern
                Pret = Convert.ToInt32(node["pret"].InnerText); // Extragem si convertim pretul
                Categorie = node["categorie"].InnerText; // Extragem categoria
                Producator = node["producator"].InnerText; // Extragem producatorul
                elemente.Add(new Produs(ID, DenumireProd, CodIntern, Pret, Categorie, Producator)); // Instantiem si adaugam noul produs in lista
            }
        }

        // Metoda pentru afisarea formatata a produselor incarcate exclusiv prin intermediul fisierului XML
        public void AfisareaPentruList()
        {
            Console.WriteLine("**********************************************************");
            Console.WriteLine("************ Produsele citite din fisier sunt: ***********\n");
            foreach (ProdusAbstract p in elemente) //pt fiecare produs p din lista elemente
            {
                p.Afisare2(); // Se afiseaza detaliile folosind metoda predefinita in clasa
            }
            Console.WriteLine("\n**********************************************************");
            Console.WriteLine("**********************************************************");
        }

        //*********INTEROGARI LINQ = un limbaj ca sql *********
        //Interogare cu produsele de la un producator

        // Metoda ce filtreaza, ordoneaza si afiseaza strict produsele care fac parte din categoria 'IT'
        public void interogare1()
        {
            IEnumerable<ProdusAbstract> rezultat1 = // Variabila pentru stocarea rezultatului extragerii LINQ
                from elem in elemente // Sursa de date (produsele din XML)
                where elem.Categorie == "IT" // Filtrul aplicat pe categorie
                orderby elem.Categorie // Criteriul de ordonare (inutila aici deoarece toate sunt IT, dar corect sintactic)
                select elem; // Selectam intregul element

            Console.WriteLine("\nProdusele din categoria IT extrase: \n");
            foreach (ProdusAbstract elem in rezultat1) // Parcurgem subsetul obtinut
            {
                Console.WriteLine(elem.ToString()); // Printam descrierea elementului convertita la string
            }
            Console.WriteLine("\n**********************************************************");
        }

        // Metoda ce filtreaza produsele din categoria 'IT' dar si limiteaza rezultatele dupa pret (maxim 2000)
        public void interogare2()
        {
            Console.WriteLine("**********************************************************");
            IEnumerable<ProdusAbstract> rezultat2 = // Stocarea rezultatului iterabil
                from elem in elemente // Sursa de date
                where elem.Categorie == "IT" && Pret <= 2000 // Conditie multipla: categorie specifica SI pret admis
                orderby elem.Categorie // Ordonare initiala
                select elem; // Extragem elementul ce respecta conditiile
            Console.WriteLine("\nProdusele din categoria IT extrase cu pret <= 2000: \n");
            foreach (ProdusAbstract elem in rezultat2) // Parcurgem colectia de rezultate
            {
                Console.WriteLine(elem.ToString()); // Afisam produsul filtrat la consola
            }
            Console.WriteLine("\n**********************************************************");
        }

        // Metoda avansata ce ordoneaza si grupeaza toate produsele in functie de proprietatea lor 'Categorie'
        public void interogare3()
        {
            var interogare_linq = // Rezultatul va fi o colectie de grupuri
            from elem in elemente // Setul initial de date
            orderby elem.Denumire // Elementele vor fi sortate alfabetic dupa denumire in interiorul fiecarui grup
            group elem by elem.Categorie into gr // Generam grupuri avand ca si cheie valoarea Categoriei
            select gr; // Selectam aceste grupuri pentru enumerare
            foreach (var gr in interogare_linq) // Iteram intai prin categorii (grupuri)
            {
                Console.WriteLine("**********************************************************");
                Console.WriteLine("\nCategoria " + gr.Key + " :\n"); // gr.Key reprezinta numele categoriei salvate
                foreach (ProdusAbstract elem in gr) // Iteram prin produsele efective apartinand categoriei curente
                {
                    Console.WriteLine(elem.ToString()); // Printam detaliile fiecarui element din grup
                }
            }
            Console.WriteLine("\n**********************************************************");
            Console.WriteLine("**********************************************************");
        }

        // Metoda getter pentru accesarea listei dinamice in care s-au citit manual produsele
        public List<Produs> GetProduse()
        {
            return prd; // Intoarce lista prd
        }
    }
}