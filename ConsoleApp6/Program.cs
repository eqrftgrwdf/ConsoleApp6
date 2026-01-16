namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BookManager bookManager = new BookManager();

            Book book1 = new Book("Book1", "Author1", 2001, 323);
            Book book2 = new Book("Book2", "Author2", 2005, 286);
            Book book3 = new Book("Book3", "Author3", 2010, 435);

            bookManager += book1;
            bookManager += book2;
            bookManager += book3;

            Console.WriteLine("All books:");
            bookManager.PrintAll();

            MenuNext.NextClr();

            Console.WriteLine($"\nCompare book1 and book2: {book1 == book2}");

            MenuNext.NextClr();

            try
            {
                bookManager -= book2;
                Console.WriteLine("\nAfter removing book2:");
                bookManager.PrintAll();
            }
            catch (BookIsNotExist e)
            {
                Console.WriteLine(e.Message);
            }

            MenuNext.NextClr();

            bookManager--;
            Console.WriteLine("\nAfter removing last book:");
            bookManager.PrintAll();

            MenuNext.NextClr();

            Console.WriteLine("\nAccess po indexu:");
            bookManager[0].Print();
        }
    }
}