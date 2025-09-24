using System.Collections.Immutable;
using System.Globalization;

namespace BibFurkan
{
    internal class Library
    {
        private string nameLib;
        public string NameLib
        {
            get { return nameLib; }
            set
            {
                if (value.Trim() == "")
                {
                    Program.FgColorRed("De naam van de bibliotheek mag niet leeg zijn!");
                }
                else
                {
                    nameLib = value;
                }
            }
        }

        private List<Book> books = new List<Book>();
        public ImmutableList<Book> Books
        {
            get { return books.ToImmutableList(); }
        }

        private Dictionary<DateTime, ReadingRoomItem> allReadingRoom = new Dictionary<DateTime, ReadingRoomItem>();
        public IReadOnlyDictionary<DateTime, ReadingRoomItem> AllReadingRoom
        {
            get { return allReadingRoom; }
        }

        public Library(string name)
        {
            this.NameLib = name;
        }

        public void AddBook(Book book)
        {
            if (book != null && !books.Contains(book))
            {
                books.Add(book);
                Program.FgColorGr($"Het boek '{book.Title}' is toegevoegd aan de bibliotheek.");
            }
            else
            {
                Program.FgColorRed("Dit boek staat er al in!");
            }
        }
        public void RemoveBook(Book book)
        {
            if (books.Remove(book))
            {
                Program.FgColorGr($"Het boek '{book.Title}' werd verwijderd uit de bibliotheek.");
            }
            else
            {
                Program.FgColorRed("Boek kon niet gevonden worden!");
            }
        }
        public Book FindBook(string title, string author)
        {
            foreach (Book book in books)
            {
                if (book.Title == title && book.Author == author)
                {
                    return book;
                }
            }
            return null;
        }
        public Book FindBookByISBN(string isbn)
        {
            foreach (Book book in books)
            {
                if (book.ISBN == isbn)
                {
                    return book;
                }
            }
            return null;
        }
        public List<Book> FindBooksByAuthor(string author)
        {
            List<Book> booksFound = new List<Book>();
            foreach (Book book in books)
            {
                if (book.Author == author)
                {
                    booksFound.Add(book);
                }
            }
            return booksFound;
        }
        public List<Book> FindBooksByPubYear(int publicationYear)
        {
            List<Book> booksFound = new List<Book>();
            foreach (Book book in books)
            {
                if (book.PublicationYear == publicationYear)
                {
                    booksFound.Add(book);
                }
            }
            return booksFound;
        }
        public void LoadBooksFromCsv(string path)
        {
            try
            {
                string[] lines = File.ReadAllLines(path);
                for (int i = 0; i < lines.Length; i++)
                {
                    string[] values = lines[i].Split(';');

                    if (values.Length >= 7)
                    {
                        Book book = new Book(values[0], values[1], this);
                        book.ISBN = values[2];
                        book.Genre = Enum.Parse<Genre>(values[3]);
                        book.PageCount = Convert.ToInt32(values[4]);
                        book.PublicationYear = Convert.ToInt32(values[5]);
                        book.Publisher = values[6];
                    }
                }
                Program.FgColorGr("Boeken zijn succesvol ingelezen!");
            }
            catch (FileNotFoundException)
            {
                Program.FgColorRed("Het bestand kon niet gevonden worden!");
            }
            catch (Exception)
            {
                Program.FgColorRed("Er is iets misgelopen bij het inlezen van de boeken!");
            }
        }
        public void ShowAllBooks()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Bibliotheek: {NameLib}\n");
            Console.ResetColor();
            foreach (Book book in books)
            {
                book.ShowInfo();
            }
        }
        public void AddNewspaper()
        {
            Console.WriteLine("Wat is de naam van de krant?");
            string title = Console.ReadLine();
            Console.WriteLine("Wat is de datum van de krant?");
            DateTime date = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("Wat is de uitgeverij van de krant?");
            string publisher = Console.ReadLine();

            NewsPaper newspaper = new NewsPaper(title, publisher, date);
            allReadingRoom.Add(DateTime.Now, newspaper);
            Program.FgColorGr("Krant is toegevoegd aan de leeszaal.");
        }
        public void AddMagazine()
        {
            Console.WriteLine("Wat is de naam van het maandblad?");
            string title = Console.ReadLine();
            Console.WriteLine("Wat is de maand van het maanblad?");
            byte month = Convert.ToByte(Console.ReadLine());
            Console.WriteLine("Wat is het jaar van het maandblad?");
            uint year = Convert.ToUInt32(Console.ReadLine());
            Console.WriteLine("Wat is de uitgeverij van het maandblad?");
            string publisher = Console.ReadLine();

            Magazine magazine = new Magazine(title, publisher, month, year);
            if (magazine.Month != null && magazine.Year != null)
            {
                allReadingRoom.Add(DateTime.Now, magazine);
                Program.FgColorGr("Maandblad is toegevoegd aan de leeszaal.");
            }
            else
            {
                Program.FgColorRed("Maandblad kon niet toegevoegd worden!");
            }
        }
        public void ShowAllMagazines()
        {
            if (allReadingRoom.Count != 0)
            {
                Program.FgColorGr("Alle maandbladen in de leeszaal:");
                foreach (var item in allReadingRoom)
                {
                    if (item.Value.Category == "Maandblad" && item.Value is Magazine)
                    {
                        Magazine magazine = (Magazine)item.Value;
                        Console.WriteLine($"- {magazine.Title} van {magazine.Month}/{magazine.Year} van uitgeverij {magazine.Publisher}");
                    }
                }
            }
            else
            {
                Program.FgColorRed("Er zijn momenteel geen maandbladen in de leeszaal.");
            }
        }
        public void ShowAllNewspapers()
        {
            if (allReadingRoom.Count != 0)
            {
                Program.FgColorGr("Alle kranten in de leeszaal:");
                foreach (var item in allReadingRoom)
                {
                    if (item.Value.Category == "Krant" && item.Value is NewsPaper)
                    {
                        NewsPaper paper = (NewsPaper)item.Value;
                        Console.WriteLine($"- {paper.Title} van {paper.Date.ToString("dddd d MMMM yyyy", new CultureInfo("nl-BE"))} van uitgeverij {paper.Publisher}");
                    }
                }
            }
            else
            {
                Program.FgColorRed("Er zijn momenteel geen kranten in de leeszaal.");
            }
        }
        public void AcquisitionsReadingRoomToday()
        {
            if (allReadingRoom.Count != 0)
            {
                Program.FgColorGr("Aanwinsten van vandaag in de leeszaal:");
                foreach (var item in allReadingRoom)
                {
                    if (item.Key.Date == DateTime.Today)
                    {
                        Console.WriteLine($"{item.Value.Title} met id {item.Value.Identification}");
                    }
                }
            }
            else
            {
                Program.FgColorRed("Jammer genoeg zijn er vandaag geen aanwinsten in de leeszaal :(");
            }
        }
    }
}