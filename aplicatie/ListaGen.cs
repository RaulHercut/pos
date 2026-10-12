using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aplicatie
{
    // Clasa generica pentru reprezentarea si gestionarea unei liste simplu inlantuite
    public class ListaGen<T>
    {
        // Clasa privata interna pentru definirea unui nod individual din lista
        private class Nod
        {
            public ListaGen<T>.Nod Next { get; set; } // Proprietate care stocheaza o referinta catre urmatorul nod din lista
            public T Data { get; set; } // Proprietate care stocheaza informatia nodului curent, de tip generic T

            // constructor clasa interna Nod
            public Nod(T t)
            {
                Next = null; // Initializam legatura catre urmatorul nod cu null (fiind ultimul element adaugat la un moment dat)
                Data = t; // Atribuim valoarea generica primita ca parametru
            }
        }

        public uint Count { get; set; } // Proprietate publica pentru a tine evidenta numarului total de elemente din lista
        private ListaGen<T>.Nod Inceput { get; set; } // Referinta catre primul element (capul) listei

        // constructor
        public ListaGen()
        {
            Inceput = null; // Lista este goala la initializare, deci Inceput indica spre null
            Count = 0; // Numarul initial de elemente este setat la 0
        }

        // Metoda care adauga un nou element generic la inceputul listei inlantuite
        public void Add(T t)
        {
            Nod n = new Nod(t); // Cream un nod nou care contine datele primite
            n.Next = Inceput; // Noul nod va indica catre vechiul inceput al listei
            Inceput = n; // Actualizam capul listei sa fie noul nod creat
            Count++; // Incrementam contorul de elemente din lista
        }

        // Metoda ce implementeaza interfata pentru a permite iterarea listei (ex. prin bucle foreach)
        public IEnumerator<T> GetEnumerator()
        {
            //traversare elementele listei inlantuite
            Nod current = Inceput; // Setam nodul curent ca fiind capul listei pentru a incepe parcurgerea
            while (current != null) // Executam bucla atata timp cat nu am ajuns la finalul listei (null)
            {
                yield return current.Data; // Returnam valoarea nodului curent si suspendam executia pana la urmatoarea iteratie
                current = current.Next; // Trecem la urmatorul nod din structura
            }
        }

    }
}