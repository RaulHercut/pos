using System; // foloseste System
using System.Collections.Generic; // foloseste colectii generice
using System.Linq; // foloseste LINQ
using System.Text; // foloseste text encoding
using System.Threading.Tasks; // foloseste sarcini asincrone
using entitati; // foloseste spatiul de nume entitati (contine clasele Angajat, Client)

namespace aplicatie // declara spatiul de nume aplicatie
{
    public class Program // clasa principala a programului
    {
        static void Main(string[] args) // metoda principala (punctul de intrare)
        {
            int i, nA, nC, ID, Salariu, Varsta; // declara variabile intregi: contor, numar angajati, numar clienti, ID, salariu, varsta
            string Nume; // declara variabila string pentru nume
            Angajat[] vA = new Angajat[10]; // declara un vector de angajati cu dimensiunea 10
            Client[] vC = new Client[10]; // declara un vector de clienti cu dimensiunea 10

            Console.Write("Cati angajati? -> "); // mesaj pentru numarul de angajati
            nA = Convert.ToInt32(Console.ReadLine()); // citeste si converteste la intreg
            Console.WriteLine(" "); // afiseaza o linie goala
            for (i = 0; i < nA; i++) // bucla pentru fiecare angajat
            {
                Console.Write("ID = "); // mesaj pentru ID
                ID = Convert.ToInt32(Console.ReadLine()); // citeste ID

                Console.Write("Nume: "); // mesaj pentru nume
                Nume = Console.ReadLine(); // citeste numele

                Console.Write("Salariu: "); // mesaj pentru salariu
                Salariu = Convert.ToInt32(Console.ReadLine()); // citeste salariul
                Console.WriteLine(); // linie goala

                vA[i] = new Angajat(ID, Nume, Salariu); // creeaza un obiect Angajat si il adauga in vector
            }

            Console.WriteLine(); // linie goala
            Console.WriteLine("***** LISTA DE ANGAJATI *****\n"); // antet lista angajati
            for (i = 0; i < nA; i++) // parcurge vectorul de angajati
            {
                vA[i].afisare(); // afiseaza fiecare angajat (metoda mostenita din Persoana)
            }
            Console.WriteLine("\n\n*****************************\n"); // separator
            Console.WriteLine(); // linie goala
            Console.Write("Cati clienti? -> "); // mesaj pentru numarul de clienti
            nC = Convert.ToInt32(Console.ReadLine()); // citeste si converteste
            Console.WriteLine(); // linie goala
            for (i = 0; i < nC; i++) // bucla pentru fiecare client
            {
                Console.Write("ID = "); // mesaj pentru ID
                ID = Convert.ToInt32(Console.ReadLine()); // citeste ID

                Console.Write("Nume: "); // mesaj pentru nume
                Nume = Console.ReadLine(); // citeste numele

                Console.Write("Varsta: "); // mesaj pentru varsta
                Varsta = Convert.ToInt32(Console.ReadLine()); // citeste varsta
                Console.WriteLine(); // linie goala

                vC[i] = new Client(ID, Nume, Varsta); // creeaza un obiect Client si il adauga in vector
            }

            Console.WriteLine(); // linie goala
            Console.WriteLine("***** LISTA DE CLIENTI *****\n"); // antet lista clienti
            for (i = 0; i < nC; i++) // parcurge vectorul de clienti
            {
                vC[i].afisare(); // afiseaza fiecare client
            }
            Console.WriteLine("\n*****************************"); // separator
            Console.WriteLine("***** Program incheiat! *****"); // mesaj de final
            Console.WriteLine("*****************************\n"); // separator final
        }
    }
}