using System; // foloseste System
using System.IO; // foloseste System.IO
using entitati; // foloseste entitati

namespace aplicatie // spatiu de nume aplicatie
{
    public class Program // clasa publica Program
    {
        static void Main(string[] args) // metoda Main, intrare in program
        {
            ProduseManager pM = new ProduseManager(); // manager produse
            ServiciiManager sM = new ServiciiManager(); // manager servicii
            PacheteManager pkM = new PacheteManager(pM, sM); // manager pachete

            int optiune; // variabila pentru optiunea din meniu

            do // inceput bucla do-while
            {
                Console.Clear(); // curata consola

                Console.WriteLine("============== MENIU PRINCIPAL =============="); // titlu meniu
                Console.WriteLine("1. Produse"); // optiunea 1
                Console.WriteLine("2. Servicii"); // optiunea 2
                Console.WriteLine("3. Pachete"); // optiunea 3
                Console.WriteLine("0. Inchidere program"); // optiunea 0
                Console.WriteLine("============================================="); // linie separatoare
                Console.Write("Alegeti optiunea: "); // mesaj asteptare input

                optiune = Convert.ToInt32(Console.ReadLine()); // citire optiune si conversie la int

                switch (optiune) // switch pe optiune
                {
                    case 1: // cazul 1 - Produse
                        {
                            Console.Clear(); // curata consola

                            // ************* PRODUSE *************

                            string DenCautat; // variabila pentru denumirea cautata

                            pM.CitireProduse(); // citire produse (tastatura)
                            pM.AfisareaTuturorProduselor(); // afisare toate produsele

                            Produs pc = new Produs(123, "", 12, 100, "", ""); // obiect produs temporar

                            if (pM.Contine(pc)) // verifica daca contine produsul pc
                            {
                                Console.WriteLine("Produsul cautat se afla in lista de produse."); // mesaj confirmare
                            }

                            Console.Write("Ce denumire de produs cautati? -> "); // intrebare utilizator
                            DenCautat = Console.ReadLine(); // citire denumire

                            if (pM.Contine(DenCautat)) // verifica daca exista denumire exacta
                            {
                                Console.WriteLine("\nProdusul cautat se afla in lista de produse.\n"); // mesaj
                            }

                            Produs[] rezultate = pM.Contine2(DenCautat); // cauta dupa fragment

                            for (int i = 0; i < rezultate.Length; i++) // parcurge rezultatele
                            {
                                if (rezultate[i] != null) // daca nu e null
                                {
                                    Console.WriteLine(rezultate[i]); // afiseaza produsul
                                }
                            }

                            Console.WriteLine("\nProdusele sortate:\n"); // mesaj sortare
                            pM.Sorteaza(); // sorteaza produsele
                            pM.AfisareaTuturorProduselor(); // afisare dupa sortare

                            pM.CitireaDinFisier(); // citire din fisier text
                            pM.AfisareaPentruList(); // afisare format lista

                            pM.interogare1(); // interogare 1
                            pM.interogare2(); // interogare 2
                            pM.interogare3(); // interogare 3

                            // Serializare
                            Console.WriteLine("\nSerializare produs:\n"); // mesaj serializare

                            Produs p1 = new Produs(2, "Ecran", 2, 500, "Telefoane", "Samsung"); // produs exemplu

                            p1.save2XML("Produse.xml"); // salvare in XML

                            Console.WriteLine("\nProdus serializat in: Produse.xml\n"); // confirmare
                            Console.WriteLine(File.ReadAllText("Produse.xml")); // afisare continut XML

                            // Deserializare
                            Produs p2 = p1.loadFromXML("Produse.xml"); // incarcare din XML

                            if (p2 != null) // daca exista
                            {
                                Console.WriteLine("\nProdusul deserializat este:\n"); // mesaj
                                p2.Afisare1(); // afisare produs deserializat
                            }

                            Console.ReadLine(); // asteapta Enter
                            break; // iesire din case
                        }

                    case 2: // cazul 2 - Servicii
                        {
                            Console.Clear(); // curata consola

                            // ************* SERVICII *************

                            string DenCautat; // variabila denumire cautata

                            Serviciu ps = new Serviciu(123, "", 12, 100, "", 8); // obiect temporar

                            sM.CitireServicii(); // citire servicii
                            sM.AfisareaTuturorServiciilor(); // afisare toate serviciile

                            sM.VerificareServiciiEgale2(); // verificare egalitate
                            sM.VerificareServiciiDiferite(); // verificare diferite

                            Serviciu sc = new Serviciu(123, "", 12, 100, "", 8); // alt obiect temporar

                            if (sM.Contine(sc)) // verifica daca contine
                            {
                                Console.WriteLine("Serviciul cautat se afla in lista de servicii."); // mesaj
                            }

                            Console.Write("Ce denumire de serviciu cautati? -> "); // intrebare
                            DenCautat = Console.ReadLine(); // citire

                            if (sM.Contine(DenCautat)) // cauta dupa denumire exacta
                            {
                                Console.WriteLine("\nServiciul cautat se afla in lista de servicii.\n"); // mesaj
                            }

                            Serviciu[] rezultat = sM.Contine2(DenCautat); // cauta dupa fragment

                            for (int i = 0; i < rezultat.Length; i++) // parcurge
                            {
                                if (rezultat[i] != null) // daca nu e null
                                {
                                    Console.WriteLine(rezultat[i]); // afiseaza
                                }
                            }

                            sM.CitireServiciiDinFisier(); // citire din fisier
                            sM.AfisareaServiciilorList(); // afisare format lista

                            sM.interogare1(); // interogare 1
                            sM.interogare2(); // interogare 2
                            sM.interogare3(); // interogare 3

                            Console.WriteLine("\n**********************************************************"); // separator

                            // Serializare
                            Console.WriteLine("Serializare serviciu:\n"); // mesaj

                            Serviciu s1 = new Serviciu(1, "Reparatie ecran", 1, 350, "Telefoane", 3); // serviciu exemplu

                            s1.save2XML("Servicii.xml"); // salvare XML

                            Console.WriteLine("Continut fisier serviciu.xml"); // mesaj
                            Console.WriteLine(File.ReadAllText("Servicii.xml")); // afisare continut

                            // Deserializare
                            Serviciu s2 = s1.loadFromXML("Servicii.xml"); // incarcare din XML

                            if (s2 != null) // daca exista
                            {
                                Console.WriteLine("\nServiciul deserializat este:\n"); // mesaj
                                s2.Afisare1(); // afisare
                            }

                            Console.ReadLine(); // asteapta Enter
                            break; // iesire din case
                        }

                    case 3: // cazul 3 - Pachete
                        {
                            Console.Clear(); // curata consola

                            // ************* PACHETE *************

                            pkM.CitirePachete(); // citire pachete
                            pkM.AfisarePachete(); // afisare pachete

                            pkM.AfisarePacheteSortate(); // afisare sortate

                            pkM.CitireaPachetelorDinFisier(); // citire din fisier

                            pkM.interogare1(); // interogare 1
                            pkM.interogare2(); // interogare 2
                            pkM.interogare3(); // interogare 3

                            pkM.AfisareaPentruList(); // afisare format lista

                            Console.WriteLine("\n**********************************************************"); // separator

                            Console.ReadLine(); // asteapta Enter
                            break; // iesire din case
                        }

                    case 0: // cazul 0 - Iesire
                        {
                            Console.WriteLine("\nProgram inchis."); // mesaj inchidere
                            break; // iesire
                        }

                    default: // optiune invalida
                        {
                            Console.WriteLine("\nOptiune invalida!"); // mesaj eroare
                            Console.ReadLine(); // asteapta Enter
                            break; // iesire
                        }
                }

            } while (optiune != 0); // repeta cat timp optiune diferita de 0
        }
    }
}