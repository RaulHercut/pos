using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using System.Xml;
using entitati;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.Linq;

namespace aplicatie
{
    // Clasa responsabila pentru gestionarea serviciilor (citire manuala sau din fisier XML, cautari, sortari si interogari LINQ)
    public class ServiciiManager
    {
        public int i, j, nSer, ID, CodIntern, DurataReparatie, Pret; // Variabile publice pentru iteratii, numar de servicii si proprietatile lor numerice
        public string DenumireSer, Categorie; // Variabile publice pentru stocarea temporara a detaliilor textuale ale serviciului

        public Serviciu ps = new Serviciu(123, "", 12, 0, "", 8); // Instantiem un obiect serviciu de referinta (dummy) folosit la verificari

        public Serviciu[] vs = new Serviciu[10]; // Vector cu dimensiune fixa pentru a stoca serviciile
        private List<Serviciu> serv = new List<Serviciu>(); // Lista privata cu dimensiune dinamica pentru stocarea serviciilor

        // Metoda pentru citirea manuala a serviciilor de la tastatura
        public void CitireServicii()
        {
            Console.Write("\nCate servicii? -> "); // Intrebam utilizatorul cate servicii doreste sa introduca
            nSer = Convert.ToInt32(Console.ReadLine()); // Preluam numarul total de servicii de citit
            j = 0; // Contorizam numarul real de servicii unice introduse cu succes
            for (i = 0; i < nSer; i++) // Iteram prin numarul de servicii dorit
            {
                /*Varianta equals
                   Servicii sc = new Servicii(ID, "", 0, "");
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
                Serviciu sc = new Serviciu(ID, "", 0, 0, 0);
                int ok = 0;
                for (int k = 0; k < j; k++)
                {
                    if (sc[k] == sc)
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
                Console.Write("\nCod serviciu: ");
                ID = Convert.ToInt32(Console.ReadLine()); // Preluam ID-ul serviciului introdus

                if (Serviciu.cautaServiciu(vs, nSer, ID) == 1) // Verificam daca ID-ul introdus este deja existent in vector
                    continue; // Sarim peste iteratia curenta daca serviciul exista deja

                Console.Write("Denumire servicu: ");
                DenumireSer = Console.ReadLine(); // Citim denumirea serviciului

                Console.Write("Codul intern al serviciului: ");
                CodIntern = Convert.ToInt32(Console.ReadLine()); // Citim codul intern

                Console.Write("Pret serviciu: ");
                Pret = Convert.ToInt32(Console.ReadLine()); // Citim pretul

                Console.Write("Categorie: ");
                Categorie = Console.ReadLine(); // Citim categoria din care face parte

                Console.Write("Durata serviciu: ");
                DurataReparatie = Convert.ToInt32(Console.ReadLine()); // Citim durata estimata de reparatie/executie

                var servi = new Serviciu(ID, DenumireSer, CodIntern, Pret, Categorie, DurataReparatie); // Instantiem noul serviciu cu datele colectate
                vs[j] = new Serviciu(ID, DenumireSer, CodIntern, Pret, Categorie, DurataReparatie); // Salvam serviciul in vectorul de servicii la pozitia curenta j
                j++; //cate produse cu cod diferit au fost adaugate
                serv.Add(servi); // Adaugam obiectul si in lista dinamica
            }
        }

        // Metoda care afiseaza la consola toate serviciile incarcate manual in vector
        public void AfisareaTuturorServiciilor()
        {
            //Console.WriteLine("*****Serviciile sunt:*****");
            for (i = 0; i < j; i++) // Parcurgem doar elementele existente efectiv (pana la j)
                vs[i].Afisare2(); // Apelam metoda de afisare specifica din clasa Serviciu
        }

        //utilizam functiile de suprascriere
        // Metoda care verifica egalitatea folosind metoda suprascrisa Equals
        public void VerificareServiciiEgale1()
        {
            for (int k = 0; k < j; k++) // Iteram prin servicii
            {
                if (vs[k].Equals(ps)) //metoda equals
                    Console.WriteLine("\nServiciu egal"); // Confirmam egalitatea daca returneaza true
            }
        }

        // Metoda care verifica egalitatea folosind operatorul suprascris ==
        public void VerificareServiciiEgale2()
        {
            for (int k = 0; k < j; k++) // Parcurgem lista
            {
                if (vs[k] == ps) //apeland operatorul == 
                    Console.WriteLine("\nServiciu egal"); // Confirmam cand conditia de egalitate este intrunita
            }
        }

        // Metoda care verifica inegalitatea folosind operatorul suprascris !=
        public void VerificareServiciiDiferite()
        {
            for (int k = 0; k < j; k++) // Parcurgem lista
            {
                if (vs[k] != ps) // Verificam starea de inegalitate intre elementul iterat si elementul de referinta
                    Console.WriteLine("\nServicii diferite"); // Afisam rezultatul
            }
        }

        // Metoda care cauta existenta unui serviciu dupa nume (returneaza un boolean)
        // cautare dupa nume
        public bool Contine(string serviciuCautat)
        {
            bool ok = false; // Initializam flag-ul rezultatului ca fiind fals
            for (int i = 0; i < j; i++) // Iteram prin vector
                if (vs[i].Denumire == serviciuCautat) // Comparam string-ul cu denumirea serviciului curent
                    ok = true; // Setam true daca avem o potrivire

            return ok; // Returnam flag-ul
        }

        // Metoda care cauta existenta unui serviciu specific bazat pe intreg obiectul (returneaza boolean)
        // cautare dupa obiect
        public bool Contine(Serviciu s)
        {
            bool ok = false; // Initializam cu fals (negasit)
            for (int i = 0; i < j; i++) // Parcurgem elementele curente
                if (vs[i] == s)   // folosim operatorul ==
                    ok = true; // Bifam gasirea

            return ok; // Returnam situatia
        }

        // Metoda ce returneaza absolut toate serviciile care se potrivesc cu un anumit nume, sub forma de vector
        // cautare dupa nume (returneaza TOATE)
        public Serviciu[] Contine2(string numeProdus)
        {

            int k = 0; // Initializam un contor pentru rezultatele gasite

            for (int i = 0; i < j; i++) // Parcurgem elementele prima data pentru a afla de cate ori apare numele
                if (vs[i].Denumire == numeProdus) // Testam conditia numelui
                {
                    k++; // Incrementam cand gasim o potrivire
                }

            Serviciu[] rezultate = new Serviciu[k]; // Alocam vectorul de rezultate exact de marimea numarului de potriviri descoperite
            k = 0; // Resetam contorul pentru a-l folosi acum ca index in noul vector
            for (int i = 0; i < j; i++) // Parcurgem a doua oara elementele vectorului original
                if (vs[i].Denumire == numeProdus) // Cautam din nou aceleasi potriviri
                {
                    rezultate[k] = vs[i]; // Atribuim referinta gasita in vectorul rezultat
                    k++; // Avansam indexul vectorului
                }
            return rezultate; // Returnam vectorul ce contine referintele filtrate
        }

        //******FISIERE+list servicii***********
        public List<ProdusAbstract> elemente = new List<ProdusAbstract>(); // Lista extinsa folosita de obicei pentru interoperabilitatea cu elemente din fisierele XML

        // Metoda responsabila cu citirea si parsarea serviciilor dintr-un fisier fizic XML
        public void CitireServiciiDinFisier()
        {
            XmlDocument doc = new XmlDocument(); // Instantiem parserul si managerul XML
            doc.Load("Servicii.xml"); // Incarcam in memorie fisierul numit "Servicii.xml"
            XmlNodeList lista = doc.DocumentElement.SelectNodes("/Servicii/Serviciu"); // Cautam si extragem in memorie toate tag-urile Serviciu din nodul radacina

            foreach (XmlNode node in lista) // Iteram prin fiecare nod XML identificat valid
            {
                ID = Convert.ToInt32(node.SelectSingleNode("id").InnerText); // Extragem ID-ul folosind SelectSingleNode din tag-ul id
                DenumireSer = node["denumire"].InnerText; // Extragem valoarea textuala din sub-nodul denumire
                CodIntern = Convert.ToInt32(node["codIntern"].InnerText); // Extragem si decodam in intreg valoarea tag-ului codIntern
                Pret = Convert.ToInt32(node["pret"].InnerText); // Acelasi lucru pentru pret
                Categorie = node["categorie"].InnerText; // Preluam stringul corespunzator categoriei
                DurataReparatie = Convert.ToInt32(node["durataReparatiei"].InnerText); // Preluam cat dureaza si facem conversia la integer
                elemente.Add(new Serviciu(ID, DenumireSer, CodIntern, Pret, Categorie, DurataReparatie)); // Generam noul serviciu pe baza datelor parsate si il integram in colectia din memorie
            }
        }

        // Metoda destinata printarii in consola strict a serviciilor extrase exclusiv din XML
        public void AfisareaServiciilorList()
        {
            Console.WriteLine("\n**********************************************************");
            Console.WriteLine("*********** Serviciile citite din fisier sunt: ***********\n");
            foreach (ProdusAbstract s in elemente) // Parcurgem lista elemente (populata via XML)
            {
                s.Afisare2(); // Afisam
            }
        }


        //*********INTEROGARI LINQ = un limbaj ca sql *********
        //Interogare cu produsele de la un producator

        // Interogare LINQ: filtreaza serviciile exclusiv dupa categoria specificata ('Reparatie') si le sorteaza alfabetic
        public void interogare1()
        {
            Console.WriteLine("\n**********************************************************");
            Console.WriteLine("**********************************************************\n");
            IEnumerable<ProdusAbstract> rezultat1 = // Interfata enumerabila prin care stocam si iteram rezultatul extragerii
            from elem in elemente // Preluam date din lista 'elemente'
                where elem.Categorie == "Reparatie" // Conditia filtrului
                orderby elem.Denumire // Criteriu de ordonare
                select elem; // Preluarea integrala a elementului

            Console.WriteLine("\nServiciile din categoria Reparatie extrase: \n");
            foreach (ProdusAbstract elem in rezultat1) // Iteram pe colectia abia extrasa cu ajutorul LINQ
            {
                Console.WriteLine(elem.ToString()); // Printam detaliile transformate in string
            }
            Console.WriteLine("\n**********************************************************");
        }

        // Interogare LINQ: filtreaza atat dupa categoria 'Reparatie' cat si dupa un prag maxim de pret (300)
        public void interogare2()
        {
            Console.WriteLine("**********************************************************");
            IEnumerable<ProdusAbstract> rezultat2 = // Stocarea iterabila in urma instructiunii de tip clauza
                from elem in elemente // Locatia sursa
                where elem.Categorie == "Reparatie" && elem.Pret <= 300 // Conditie compusa cu operatul SI logic
                orderby elem.Denumire // Ordonarea alfabetica pe nume
                select elem; // Selectam structurile conform regulilor setate anterior
            Console.WriteLine("\nServiciile din categoria Reparatie extrase cu pret <= 300: \n");
            foreach (ProdusAbstract elem in rezultat2) // Parcurgerea iteratiei prelucrate
            {
                Console.WriteLine(elem.ToString()); // Afisarea cu ajutorul metodei de instanta
            }
            Console.WriteLine("\n**********************************************************");
        }

        // Interogare LINQ: grupeaza (fara filtru WHERE predefinit) si afiseaza serviciile structurate dupa categoria din care fac parte
        public void interogare3()
        {
            Console.WriteLine("**********************************************************");
            var interogare_linq = // Definim colectia fara un tip fix (var), fiindca lucram cu Key-Value pairs generate de group by
            from elem in elemente // Baza de unde extragem datele
            orderby elem.Denumire // Sortare intiala
            group elem by elem.Categorie into gr // Impartirea datelor in grupuri logice folosind Categorie pe post de cheie logica
            select gr; // Finalizarea selectiei grupurilor
            foreach (var gr in interogare_linq) // Bucle pentru interogarea si navigarea printre rezultatele multiple grupate
            {
                Console.WriteLine("\t\nCategoria " + gr.Key + ":\n"); // Extragem string-ul care defineste categoria grupului
                foreach (ProdusAbstract elem in gr) // Bucla secundara pentru extragerea fiecarui element care face parte din sub-colectia curenta (grup)
                {
                    Console.WriteLine(elem.ToString()); // Tiparirea la iesire a detaliilor
                }
            }
        }
        // Metoda tip getter pentru accesarea controlata (citire) a listei private in care salvam initial serviciile
        //Metoda e utilizata in cadrul interfetei implementata cu Blazor 
        public List<Serviciu> GetServicii()
        {
            return serv; // Returneaza pointer-ul/referinta catre obiectul List<Serviciu>
        }
    }
}