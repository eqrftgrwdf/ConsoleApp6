namespace ConsoleApp6
{
    public class BookManager
    {
        private List<Book> books = new List<Book>();

        public static BookManager operator +(BookManager manager, Book book)
        {
            manager.books.Add(book);
            return manager;
        }
        public static BookManager operator -(BookManager manager, Book book)
        {
            if (!manager.books.Remove(book)) throw new BookIsNotExist();
            return manager;
        }
        public static BookManager operator --(BookManager manager)
        {
            if (manager.books.Count > 0)
            {
                manager.books.RemoveAt(manager.books.Count - 1);
            }
            return manager;
        }
        public Book this[int index]
        {
            get => books[index];
            set => books[index] = value;
        }
        public void PrintAll()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("No books in bookmanager");
                return;
            }

            foreach (var book in books)
            {
                book.Print();
            }
        }
    }
    public class MenuNext()
    {
        public static void NextClr()
        {
            Console.Write("\n> ");
            Console.ReadKey();
            Console.Clear();
        }
    }
}