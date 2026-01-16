namespace ConsoleApp6
{
    class BookIsNotExist : Exception
    {
        public BookIsNotExist() : base("Book does not exist") { }
    }

    public class Book
    {
        public string _title;
        public string _author;
        public int _year;
        public int _pagesQ;

        public Book(string title, string author, int year, int pages)
        {
            _title = title;
            _author = author;
            _year = year;
            _pagesQ = pages;
        }
        public void Print()
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine($" \"{_title}\"");
            Console.WriteLine($"  {_author}\n  {_year} year\n  {_pagesQ} pages");
            Console.WriteLine("-------------------------");
        }
        public static bool operator ==(Book a, Book b)
        {
            if (a is null || b is null) return false;
            return a._title == b._title && a._author == b._author && a._year == b._year && a._pagesQ == b._pagesQ;
        }
        public static bool operator !=(Book a, Book b)
        {
            return !(a == b);
        }
    }
}