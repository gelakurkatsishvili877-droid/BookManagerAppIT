using System;
using System.Collections.Generic;
using System.Linq;

namespace BookManagerApp
{
   
    public class BookManager
    {
       
        private readonly List<Book> _books = new List<Book>();

        public int Count => _books.Count;

        public void AddBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            bool alreadyExists = _books.Any(b =>
                b.Title.Equals(book.Title, StringComparison.OrdinalIgnoreCase) &&
                b.Author.Equals(book.Author, StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
                throw new InvalidOperationException("This book is already in the list.");

            _books.Add(book);
        }

        public void DisplayAllBooks()
        {
            if (_books.Count == 0)
            {
                Console.WriteLine("The list is empty.");
                return;
            }

            Console.WriteLine($"--- All books ({_books.Count}) ---");
            for (int i = 0; i < _books.Count; i++)
            {
                
                Console.WriteLine($"{i + 1}. {_books[i].GetDetails()}");
            }
        }

        
        public List<Book> SearchByTitle(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Search text cannot be empty.");

            return _books
                .Where(b => b.Title.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
