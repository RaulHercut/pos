using System; 
using System.Collections.Generic; // foloseste colectii generice
using System.Linq; // foloseste LINQ
using System.Text; // foloseste text encoding
using System.Threading.Tasks; // foloseste sarcini asincrone

namespace entitati // declara spatiul de nume entitati
{
    public interface IPackageable // interfata pentru obiecte care pot fi adaugate in pachete
    {
        bool canAddToPackage(Pachet pachet); // metoda care verifica daca obiectul poate fi adaugat intr-un pachet
    }
}