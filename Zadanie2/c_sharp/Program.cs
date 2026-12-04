using System;

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public bool IsAvailable { get; set; }

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
        IsAvailable = true;
    }

    public void DisplayInfo()
    {
        string status;
        if (IsAvailable)
        {
            status = "Dostępna";
        }
        else
        {
            status = "Wypożyczona";
        }

        Console.WriteLine($"Książka: {Title} - {Author} ({status})");
    }
}

class Member
{
    public string Name { get; set; }
    public string MemberId { get; set; }

    public Member(string name, string memberId)
    {
        Name = name;
        MemberId = memberId;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Czytelnik: {Name}, Nr karty: {MemberId}");
    }
}

class Loan
{
    public Book Book { get; set; }
    public Member Member { get; set; }
    public string LoanDate { get; set; }
    public bool IsReturned { get; set; }

    public Loan(Book book, Member member, string loanDate)
    {
        Book = book;
        Member = member;
        LoanDate = loanDate;
        IsReturned = false;
        Book.IsAvailable = false;
    }
    public void ReturnBook()
    {
        IsReturned = true;
        Book.IsAvailable = true;
        Console.WriteLine($"Zwrócono książkę: {Book.Title}");
    }

    public void DisplayInfo()
    {
        string status;
        if (IsReturned)
        {
            status = "Zwrócona";
        }
        else
        {
            status = "W trakcie wypożyczenia";
        }

        Console.WriteLine($"Wypożyczenie z dnia {LoanDate} ({status}):");
        Book.DisplayInfo();
        Member.DisplayInfo();
    }
}

class Program
{
    static void Main()
    {
        Book book1 = new Book("Wiedźmin", "Andrzej Sapkowski");
        Book book2 = new Book("Czysty kod", "Robert C. Martin");
        Member member1 = new Member("Anna Kowalska", "101");

        book1.DisplayInfo();
        Console.WriteLine("---");

        Loan loan1 = new Loan(book1, member1, "2026-11-30");
        loan1.DisplayInfo();
        Console.WriteLine("---");

        loan1.ReturnBook();
        loan1.DisplayInfo();
    }
}