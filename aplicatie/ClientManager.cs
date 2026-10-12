using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using entitati;

namespace aplicatie
{
    // Clasa responsabila pentru gestionarea clientilor (operatiuni de citire, afisare si stocare).
    public class ClientManager
    {
        public int i, nC, ID, Varsta; // Variabile publice folosite temporar pentru citirea si prelucrarea datelor (iteratori, numar clienti, date client)
        public string Nume; // Variabila publica pentru stocarea temporara a numelui clientului citit

        public Client[] vC = new Client[10]; // Vector cu o dimensiune fixa de 10 elemente pentru stocarea clientilor
        private List<Client> clienti = new List<Client>(); // Lista privata folosita pentru stocarea dinamica a clientilor

        // Metoda care citeste datele clientilor de la tastatura si ii adauga in colectii
        public void CitireClient()
        {
            Console.WriteLine();
            Console.WriteLine("Cati clienti? -> "); // Solicitam utilizatorului numarul de clienti pe care doreste sa-i introduca
            nC = Convert.ToInt32(Console.ReadLine());

            for (i = 0; i < nC; i++) // Parcurgem un for pentru a citi datele fiecarui client in parte
            {
                Console.Write("ID = "); // Citire ID client
                ID = Convert.ToInt32(Console.ReadLine());

                Console.Write("Nume: "); // Citire Nume client
                Nume = Console.ReadLine();

                Console.Write("Varsta: "); // Citire Varsta client
                Varsta = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                var client = new Client(ID, Nume, Varsta); // Crearea unei noi instante a clasei Client cu datele citite
                vC[i] = new Client(ID, Nume, Varsta); // Adaugam clientul in vectorul vC la pozitia i
                clienti.Add(client); // Adaugam clientul in lista dinamica 'clienti'
            }
        }

        // Metoda care afiseaza la consola toti clientii stocati in vector
        public void AfisareaTuturorAngajatilor()
        {
            Console.WriteLine();
            Console.WriteLine("***** LISTA DE CLIENTI *****");
            for (i = 0; i < nC; i++) // Parcurgem vectorul de clienti pana la numarul de clienti introdusi (nC)
            {
                vC[i].afisare(); // Apelam metoda 'afisare()' a fiecarui obiect Client din vector
            }
        }

        // Metoda care returneaza lista dinamica de clienti
        public List<Client> GetClienti()
        {
            return clienti; // Returneaza referinta catre lista privata 'clienti'
        }

    }
}