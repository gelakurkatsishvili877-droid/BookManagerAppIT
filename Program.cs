using System;
using System.Globalization;
using System.Text;

namespace BookManagerApp
{
    class Program
    {
        static readonly BookManager Manager = new BookManager();

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== Book Manager ===");
                Console.WriteLine("1. Add a book");
                Console.WriteLine("2. Show all books");
                Console.WriteLine("3. Search by title");
                Console.WriteLine("4. Load example books");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1": AddBookFlow(); break;
                    case "2": Manager.DisplayAllBooks(); break;
                    case "3": SearchFlow(); break;
                    case "4": LoadExamples(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice. Enter 0, 1, 2, 3 or 4."); break;
                }
            }
        }

        

        static void AddBookFlow()
        {
            string title = ReadText("Title: ");
            string author = ReadText("Author: ");
            int year = ReadYear();

            Book book;
            if (AskYesNo("Is it an e-book? (y/n): "))
            {
                double size = ReadFileSize();
                book = new Ebook(title, author, year, size);
            }
            else
            {
                book = new Book(title, author, year);
            }

            try
            {
                Manager.AddBook(book);
                Console.WriteLine("Book added successfully.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static void SearchFlow()
        {
            string text = ReadText("Enter title to search: ");
            var results = Manager.SearchByTitle(text);

            if (results.Count == 0)
            {
                Console.WriteLine("No books found.");
                return;
            }

            Console.WriteLine($"Found {results.Count} book(s):");
            for (int i = 0; i < results.Count; i++)
                Console.WriteLine($"{i + 1}. {results[i].GetDetails()}");
        }

        static void LoadExamples()
        {
            var examples = new Book[]
            {
                new Book("The Hobbit", "J.R.R. Tolkien", 1937),
                new Book("1984", "George Orwell", 1949),
                new Ebook("Clean Code", "Robert C. Martin", 2008, 4.5)
            };

            int added = 0;
            foreach (var book in examples)
            {
                try
                {
                    Manager.AddBook(book);
                    added++;
                }
                catch (InvalidOperationException)
                {
                    
                }
            }

            Console.WriteLine($"{added} example book(s) added.");
        }

        

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();

                if (input.Length > 0)
                    return input;

                Console.WriteLine("This field cannot be empty. Try again.");
            }
        }

        static int ReadYear()
        {
            while (true)
            {
                Console.Write($"Publication year ({Book.MinYear}-{Book.MaxYear}): ");

                if (int.TryParse(Console.ReadLine(), out int year) &&
                    year >= Book.MinYear && year <= Book.MaxYear)
                {
                    return year;
                }

                Console.WriteLine($"Invalid year. Enter a whole number between {Book.MinYear} and {Book.MaxYear}.");
            }
        }

        static double ReadFileSize()
        {
            while (true)
            {
                Console.Write("File size in MB: ");
                string input = (Console.ReadLine() ?? string.Empty).Trim().Replace(',', '.');

                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double size)
                    && size > 0)
                {
                    return size;
                }

                Console.WriteLine("Invalid size. Enter a number bigger than zero, for example 2.5");
            }
        }

        static bool AskYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

                if (answer == "y" || answer == "yes") return true;
                if (answer == "n" || answer == "no") return false;

                Console.WriteLine("Please type y or n.");
            }
        }
    }
}
