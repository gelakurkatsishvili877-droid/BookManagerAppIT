using System;
using System.Globalization;

namespace BookManagerApp
{
   
    public class Ebook : Book
    {
        private double _fileSizeMb;

        public double FileSizeMb
        {
            get => _fileSizeMb;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("File size must be more than zero.");
                _fileSizeMb = value;
            }
        }

      
        public Ebook(string title, string author, int year, double fileSizeMb)
            : base(title, author, year)
        {
            FileSizeMb = fileSizeMb;
        }

       
        public override string GetDetails()
        {
            string size = FileSizeMb.ToString("0.0", CultureInfo.InvariantCulture);
            return $"[E-book] \"{Title}\" by {Author} ({Year}), {size} MB";
        }
    }
}
