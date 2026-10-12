using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using entitati;

namespace aplicatie
{
    // Clasa responsabila pentru gestionarea angajatilor (operatiuni de citire, afisare si stocare).
    public class AngajatManager
    {
        
        public int i, nA, nC, ID, Salariu, Varsta; // Variabile publice folosite temporar pentru citirea si prelucrarea datelor (iteratori, numar angajati, date angajat)
        public string Nume; // Variabila publica pentru stocarea temporara a numelui angajatului citit
        public Angajat[] vA = new Angajat[10]; // Vector cu o dimensiune fixa de 10 elemente pentru stocarea angajatilor
        private List<Angajat> angaj = new List<Angajat>(); // Lista privata folosita pentru stocarea dinamica a angajatilor

        // Metoda care citeste datele angajatilor de la tastatura si ii adauga in colectii
        public void CitireAngajati()
        {
            Console.WriteLine("Cati angajati?"); // Solicitam utilizatorului numarul de angajati pe care doreste sa-i introduca
            nA = Convert.ToInt32(Console.ReadLine());

            for (i = 0; i < nA; i++) // Parcurgem un for pentru a citi datele fiecarui angajat in parte
            {
                Console.Write("ID = "); // Citire ID angajat
                ID = Convert.ToInt32(Console.ReadLine());

                Console.Write("Nume: ");  // Citire Nume angajat
                Nume = Console.ReadLine();

                Console.Write("Salariu: "); // Citire Salariu angajat
                Salariu = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                var angaja = new Angajat(ID, Nume, Salariu); // Crearea unei noi instante a clasei Angajat cu datele citite
                vA[i] = new Angajat(ID, Nume, Salariu); // Adaugam angajatul in vectorul vA la pozitia i
                angaj.Add(angaja); // Adaugam angajatul in lista dinamica 'angaj'
            }
        }

        // Metoda care afiseaza la consola toti angajatii stocati in vector.
        public void AfisareaTuturorAngajatilor()
        {
            Console.WriteLine();
            Console.WriteLine("***** LISTA DE ANGAJATI *****");

            
            for (i = 0; i < nA; i++) // Parcurgem vectorul de angajati pana la numarul de angajati introdusi (nA)
            {
                vA[i].afisare(); // Apelam metoda 'afisare()' a fiecarui obiect Angajat din vector
            }
        }

        // Metoda care returneaza lista dinamica de angajati.
        public List<Angajat> GetAngajati()
        {
            return angaj; // Returneaza referinta catre lista privata 'angaj'
        }
    }
}