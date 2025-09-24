using System.Globalization;

namespace BibFurkan
{
    internal class Book : ILendable
    {
        private Genre genre;
        public Genre Genre
        {
            get { return genre; }
            set { genre = value; }
        }

        private string title;
        public string Title
        {
            get { return title; }
            set
            {
                if (value.Trim() == "")
                {
                    throw new EmptyBookDataException("Titel mag niet leeg zijn!");
                }
                else
                {
                    title = value;
                }
            }
        }

        private string author;
        public string Author
        {
            get { return author; }
            set
            {
                if (value.Trim() == "")
                {
                    throw new EmptyBookDataException("Auteur mag niet leeg zijn!");
                }
                else
                {
                    author = value;
                }
            }
        }

        private string isbn;
        public string ISBN
        {
            get { return isbn; }
            set
            {
                if (value.Length != 13 || !value.All(char.IsDigit))
                {
                    Program.FgColorRed("ISBN moet uit exact 13 cijfers bestaan!");
                }
                else
                {
                    isbn = value;
                }
            }
        }

        private int? pageCount;
        public int? PageCount
        {
            get { return pageCount; }
            set
            {
                if (value != null && value > 0)
                {
                    pageCount = value;
                }
                else
                {
                    pageCount = null;
                    throw new InvalidPageCountException("Aantal pagina’s moet groter zijn dan 0!");
                }
            }
        }

        private int? publicationYear;
        public int? PublicationYear
        {
            get { return publicationYear; }
            set
            {
                if (value != null && value > 0 && value <= DateTime.Now.Year)
                {
                    publicationYear = value;
                }
                else
                {
                    publicationYear = null;
                    Program.FgColorRed("Ongeldig publicatiejaar!");
                }
            }
        }

        private string publisher;
        public string Publisher
        {
            get { return publisher; }
            set
            {
                if (value.Trim() == "")
                {
                    throw new EmptyBookDataException("Uitgever mag niet leeg zijn!");
                }
                else
                {
                    publisher = value;
                }
            }
        }

        public bool IsAvailable { get; set; }

        public Book(string title, string author, Library library)
        {
            this.Title = title;
            this.Author = author;
            this.IsAvailable = true;
            if (library != null)
            {
                library.AddBook(this);
            }
        }
        public DateTime BorrowingDate { get; set; }
        public int BorrowDays { get; set; }

        public void ShowInfo()
        {
            Console.WriteLine("\nBoekgegevens:");
            Console.WriteLine($"Titel:\t\t\t{Title}");
            Console.WriteLine($"Auteur:\t\t\t{Author}");
            Console.WriteLine($"ISBN:\t\t\t{ISBN}");
            Console.WriteLine($"Genre:\t\t\t{Genre}");
            Console.WriteLine($"Aantal pagina’s:\t{PageCount}");
            Console.WriteLine($"Jaar van uitgave:\t{PublicationYear}");
            Console.WriteLine($"Uitgever:\t\t{Publisher}");
            Console.WriteLine($"Beschikbaar:\t\t{(IsAvailable ? "JA" : "NEE")}");
        }
        public void Borrow()
        {
            if (IsAvailable)
            {
                BorrowingDate = DateTime.Now;

                if (Genre == Genre.Schoolboek)
                {
                    BorrowDays = 10;
                }
                else
                {
                    BorrowDays = 20;
                }
                IsAvailable = false;
                Program.FgColorGr($"Boek ontleend\nTen laatste terugbrengen op {BorrowingDate.AddDays(BorrowDays).ToString("dddd d MMMM yyyy", new CultureInfo("nl-BE"))}!");
            }
            else
            {
                Program.FgColorRed("Dit boek is momenteel niet beschikbaar!");
            }
        }
        public void Return()
        {
            IsAvailable = true;
            if (DateTime.Today > BorrowingDate.AddDays(BorrowDays))
            {
                Program.FgColorRed("Dit boek werd te laat binnengebracht!");
            }
            else
            {
                Program.FgColorGr("Dit boek werd op tijd teruggebracht.");
            }
        }
    }
}
