namespace BibFurkan
{
    internal class Program
    {
        static string libraryName = "Bib-Furky";
        static Library library;
        static string path = @".\Boeken.csv";
        static void Main(string[] args)
        {
            Welcome();
            bool proceed = true;
            while (proceed)
            {
                switch (ShowMenu())
                {
                    case 1:
                        HandleAddBook();
                        break;

                    case 2:
                        HandleAddBookInfo();
                        break;

                    case 3:
                        HandleShowBookInfo();
                        break;

                    case 4:
                        HandleFindBook();
                        break;

                    case 5:
                        HandleDeleteBook();
                        break;

                    case 6:
                        library.ShowAllBooks();
                        break;

                    case 7:
                        library.LoadBooksFromCsv(path);
                        break;

                    case 8:
                        library.AddNewspaper();
                        break;

                    case 9:
                        library.AddMagazine();
                        break;

                    case 10:
                        library.ShowAllNewspapers();
                        break;

                    case 11:
                        library.ShowAllMagazines();
                        break;

                    case 12:
                        library.AcquisitionsReadingRoomToday();
                        break;

                    case 13:
                        HandleBorrowBook();
                        break;

                    case 14:
                        HandleReturnBook();
                        break;

                    case 0:
                        proceed = GoodBye();
                        break;

                    default:
                        FgColorRed("Ongeldige keuze!");
                        break;
                }
            }
        }
        public static void FgColorGr(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        public static void FgColorRed(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        public static void Welcome()
        {
            library = new Library(libraryName);
            FgColorGr($"Welkom bij {libraryName}");
        }
        static bool GoodBye()
        {
            FgColorGr($"Bedankt voor het gebruiken van {libraryName}!");
            return false;
        }
        static int ShowMenu()
        {
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("\nWat wil je doen?");
            Console.WriteLine("1. Boek toevoegen (titel + auteur)");
            Console.WriteLine("2. Informatie aanvullen aan een bestaand boek");
            Console.WriteLine("3. Boekinfo tonen (op titel + auteur)");
            Console.WriteLine("4. Boek opzoeken (submenu)");
            Console.WriteLine("5. Boek verwijderen");
            Console.WriteLine("6. Alle boeken tonen");
            Console.WriteLine("7. CSV-bestand inlezen");
            Console.WriteLine("8. Krant toevoegen");
            Console.WriteLine("9. Maandblad toevoegen");
            Console.WriteLine("10. Alle kranten tonen");
            Console.WriteLine("11. Alle maandbladen tonen");
            Console.WriteLine("12. Aanwinsten van vandaag in de leeszaal tonen");
            Console.WriteLine("13. Boek ontlenen");
            Console.WriteLine("14. Boek terugbrengen");
            Console.WriteLine("0. Stoppen");
            int choice = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();
            Console.Clear();
            return choice;
        }
        static void HandleAddBook()
        {
            try
            {
                Console.Write("Titel van het boek: ");
                string title = Console.ReadLine();
                Console.Write("Auteur van het boek: ");
                string author = Console.ReadLine();

                Book newBook = new Book(title, author, library);
            }
            catch (EmptyBookDataException ex)
            {
                FgColorRed($"Fout bij het toevoegen van een boek: {ex.Message}");
            }
            catch (Exception)
            {
                FgColorRed("Er is iets misgelopen!");
            }
        }
        static void HandleAddBookInfo()
        {
            Console.Write("Titel van het boek: ");
            string title = Console.ReadLine();
            Console.Write("Auteur van het boek: ");
            string author = Console.ReadLine();

            Book addBookInfo = library.FindBook(title, author);
            if (addBookInfo != null)
            {
                try
                {
                    bool keepAdding = true;
                    while (keepAdding)
                    {
                        Console.WriteLine("Wat wilt u aanvullen?");
                        Console.WriteLine("1. ISBN\n2. Genre\n3. Pagina's\n4. Publicatiejaar\n5. Uitgever");
                        int choice = Convert.ToInt32(Console.ReadLine());
                        switch (choice)
                        {
                            case 1:
                                Console.WriteLine("Geef het ISBN-nummer (13 cijfers):");
                                addBookInfo.ISBN = Console.ReadLine();
                                break;

                            case 2:
                                Console.WriteLine("Geef het genre in (Fictie, NonFictie, Fantasie, Wetenschap, Mysterie, Thriller, Biografie, Roman):");
                                addBookInfo.Genre = Enum.Parse<Genre>(Console.ReadLine());
                                break;

                            case 3:
                                Console.Write("Aantal pagina's: ");
                                addBookInfo.PageCount = Convert.ToInt32(Console.ReadLine());
                                break;

                            case 4:
                                Console.Write("Publicatiejaar: ");
                                addBookInfo.PublicationYear = Convert.ToInt32(Console.ReadLine());
                                break;

                            case 5:
                                Console.Write("Uitgever: ");
                                addBookInfo.Publisher = Console.ReadLine();
                                break;

                            default:
                                FgColorRed("Ongeldige keuze!");
                                break;
                        }
                        Console.WriteLine("Wenst u nog iets aan te vullen? [ja/nee]");
                        string addMore = Console.ReadLine();
                        if (!(addMore.ToLower() == "ja"))
                        {
                            keepAdding = false;
                        }
                    }
                }
                catch (EmptyBookDataException ex)
                {
                    FgColorRed($"Fout bij het toevoegen van een boek: {ex.Message}");
                }
                catch (InvalidPageCountException ex)
                {
                    FgColorRed($"Fout bij het aantal pagina's: {ex.Message}");
                }
                catch (Exception)
                {
                    FgColorRed("Er is iets misgelopen!");
                }
            }
            else
            {
                FgColorRed("Boek kon niet gevonden worden!");
            }
        }
        static void HandleShowBookInfo()
        {
            Console.Write("Titel van het boek: ");
            string title = Console.ReadLine();
            Console.Write("Auteur van het boek: ");
            string author = Console.ReadLine();

            Book infoBook = library.FindBook(title, author);
            if (infoBook != null)
            {
                infoBook.ShowInfo();
            }
            else
            {
                FgColorRed("Boek kon niet gevonden worden!");
            }
        }
        static void HandleFindBook()
        {
            Console.WriteLine("Boek zoeken op:");
            Console.WriteLine("1. ISBN\n2. Auteur\n3. Publicatiejaar");
            int choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Geef het ISBN-nummer:");
                    string isbn = Console.ReadLine();

                    Book bookISBN = library.FindBookByISBN(isbn);
                    if (bookISBN != null)
                    {
                        bookISBN.ShowInfo();
                    }
                    else
                    {
                        FgColorRed("Boek kon niet gevonden worden!");
                    }
                    break;

                case 2:
                    Console.Write("Geef de auteur: ");
                    string author = Console.ReadLine();

                    List<Book> booksAuthor = library.FindBooksByAuthor(author);
                    if (booksAuthor.Count == 0)
                    {
                        FgColorRed($"Er werden geen boeken van {author} gevonden!");
                    }
                    else
                    {
                        foreach (Book book in booksAuthor)
                        {
                            book.ShowInfo();
                        }
                    }
                    break;

                case 3:
                    Console.Write("Geef het publicatiejaar: ");
                    int pubYear = Convert.ToInt32(Console.ReadLine());

                    List<Book> booksByYear = library.FindBooksByPubYear(pubYear);
                    if (booksByYear.Count == 0)
                    {
                        FgColorRed("Boek kon niet gevonden worden!");
                    }
                    else
                    {
                        foreach (Book book in booksByYear)
                        {
                            book.ShowInfo();
                        }
                    }
                    break;

                default:
                    FgColorRed("Ongeldige keuze!");
                    break;
            }
        }
        public static void HandleDeleteBook()
        {
            Console.Write("Titel van het boek: ");
            string title = Console.ReadLine();
            Console.Write("Auteur van het boek: ");
            string author = Console.ReadLine();

            Book deleteBook = library.FindBook(title, author);
            if (deleteBook != null)
            {
                library.RemoveBook(deleteBook);
            }
        }
        static void HandleBorrowBook()
        {
            Console.Write("Titel van het boek: ");
            string title = Console.ReadLine();
            Console.Write("Auteur van het boek: ");
            string author = Console.ReadLine();

            Book borrowBook = library.FindBook(title, author);
            if (borrowBook != null)
            {
                borrowBook.Borrow();
            }
            else
            {
                FgColorRed("Boek kon niet gevonden worden!");
            }
        }
        static void HandleReturnBook()
        {
            Console.Write("Titel van het boek: ");
            string title = Console.ReadLine();
            Console.Write("Auteur van het boek: ");
            string author = Console.ReadLine();

            Book returnBook = library.FindBook(title, author);
            if (returnBook != null)
            {
                returnBook.Return();
            }
            else
            {
                FgColorRed("Boek kon niet gevonden worden!");
            }
        }
    }
}
