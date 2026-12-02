using System;

namespace BookManagerApp
{

    public class Book
    {
        public const int MinYear = 1;
        public static int MaxYear => DateTime.Now.Year;

     
        private string _title = string.Empty;
        private string _author = string.Empty;
        private int _year;

     
        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be empty.");
                _title = value.Trim();
            }
        }

        public string Author
        {
            get => _author;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Author cannot be empty.");
                _author = value.Trim();
            }
        }

        public int Year
        {
            get => _year;
            set
            {
                if (value < MinYear || value > MaxYear)
                    throw new ArgumentException($"Year must be between {MinYear} and {MaxYear}.");
                _year = value;
            }
        }

        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

       
        public virtual string GetDetails()
        {
            return $"[Book] \"{Title}\" by {Author} ({Year})";
        }
    }
}
