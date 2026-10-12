using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace entitati
{
    // Clasa Angajat care mosteneste functionalitatile clasei de baza Persoana
    public class Angajat : Persoana
    {
        public int Salariu { get; set; } // Proprietate publica pentru stocarea si accesarea salariului angajatului

        // Constructorul clasei Angajat care preia parametrii si apeleaza constructorul clasei de baza (Persoana) folosind ': base'
        public Angajat(int ID, string Nume, int salariu)
            : base(ID, Nume) // Trimitem ID-ul si Numele catre constructorul clasei parinte
        {
            Salariu = salariu; // Initializam proprietatea Salariu a clasei curente cu valoarea primita ca parametru
        }

        // Suprascrierea metodei 'afisare' din clasa de baza pentru a include si informatiile specifice angajatului
        public override void afisare()
        {
            base.afisare(); // Apelam mai intai metoda de afisare din clasa parinte (care va printa, de regula, ID-ul si Numele)
            Console.Write(Salariu); // Afisam in continuare salariul angajatului
        }
        // Metoda pentru calcularea salariului total (exemplu de supraincarcare a metodelor / method overloading cu 2 parametri)
        public int calculSalariu(int salariu_baza, int bonusuri)
        {
            return salariu_baza + bonusuri; // Returneaza suma dintre salariul de baza si bonusurile primite
        }

        // Metoda pentru calcularea salariului total care include si retinerile (supraincarcare cu 3 parametri)
        public int calculSalariu(int salariu_baza, int bonusuri, int retineri)
        {
            return salariu_baza + bonusuri - retineri; // Returneaza salariul final scazand retinerile din venitul brut (baza + bonusuri)
        }
    }
}