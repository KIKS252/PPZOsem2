
class Book:
    def __init__(self, title, author):
        self.title = title
        self.author = author
        self.is_available = True

    def display_info(self):
        if self.is_available:
            status = "Dostępna"
        else:
            status = "Wypożyczona"

        print(f"Książka: {self.title} - {self.author} ({status})")


class Member:
    def __init__(self, name, member_id):
        self.name = name
        self.member_id = member_id

    def display_info(self):
        print(f"Czytelnik: {self.name}, Nr karty: {self.member_id}")


class Loan:
    def __init__(self, book, member, loan_date):
        self.book = book
        self.member = member
        self.loan_date = loan_date
        self.is_returned = False
        self.book.is_available = False

    def return_book(self):
        self.is_returned = True
        self.book.is_available = True
        print(f"Zwrócono książkę: {self.book.title}")

    def display_info(self):
        if self.is_returned:
            status = "Zwrócona"
        else:
            status = "W trakcie wypożyczenia"

        print(f"Wypożyczenie z dnia {self.loan_date} ({status}):")
        self.book.display_info()
        self.member.display_info()


book1 = Book("Wiedźmin", "Andrzej Sapkowski")
book2 = Book("Czysty kod", "Robert C. Martin")
member1 = Member("Anna Kowalska", "101")

book1.display_info()
print("---")

loan1 = Loan(book1, member1, "2026-11-30")
loan1.display_info()
print("---")

loan1.return_book()
loan1.display_info()