using System;

    
    public class Ksiazka
    {
        public string tytul;
        public string autor;
        public string nrISBN;
        public int id;
    }
    
    public class Wypozyczajacy
    {
        public string imie;
        public string nazwisko;
        public int PESEL;
        List<Ksiazka> WypozyczoneKsiazki = new List<Ksiazka>();
      
    }
    
class Biblioteka
{
    public void DodajKsiazke(string tytul, string autor, string nrISBN)
    {
        //lista, wektory?
    }
    public void DodajOsobe(string imie, string nazwisko, int PESEL)
    {
        //lista, wektory?
    }
}    

class Program
{
    static void Main()
    {
        //obiekt biblioteki
    }
}