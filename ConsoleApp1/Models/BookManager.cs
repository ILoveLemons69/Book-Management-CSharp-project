using ConsoleApp1.Helpers;
using System.Globalization;

namespace ConsoleApp1.Models
{
    internal static class BookManager
    {
        public static SortedList<int, Books> BooksList = new SortedList<int, Books>();
        public static JsonHelper jsonHelper = new JsonHelper();
        public static string ProjectPath = System.IO.Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..",
            "Saved Files",
            "SavedBooks.json"
        );

        // Load books
        public static void ShowBooks()
        {
            foreach (var book in BooksList.Values)
            {
                if (book != null)
                {
                    Console.WriteLine($"[{book.Id}] {book.Title} - {book.AuthorName}, released in {book.ReleaseDate.ToString("yyyy/MM/dd")}");
                }
                else
                {
                    Console.WriteLine("There are no books to display!");
                }
            }
        }

        // Load Books depending on the given value
        public static void SearchBooksByName(string value)
        {
            var matchedBooks = BooksList.Values
                .Where(book => book.Title.Contains(value, StringComparison.OrdinalIgnoreCase));
            if (matchedBooks != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nLIST of the found BOOKs");
                Console.ForegroundColor = ConsoleColor.White;
                int i = 0;
                foreach (var book in matchedBooks)
                {
                    Console.WriteLine(book.Title);
                    i++;
                }
                if (i == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("No Books were found!");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
            else
            {
                Console.WriteLine("No Books were found!");
            }
        }
        
        // Delete a certain Book by its ID
        public static async Task DeleteBooks(int id)
        {
            bool deleted = await jsonHelper.Delete(BooksList, id);

            if (deleted)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nBook deleted successfully!\n");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nBook with this ID was not found!\n");
            }

            Console.ForegroundColor = ConsoleColor.White;
        }

        // Delete all Books
        public static async Task ClearBooks()
        {
            await jsonHelper.ClearFile();

            BooksList.Clear();

            Books.IdCounter = 0;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nAll books have been deleted successfully!\n");
            Console.ForegroundColor = ConsoleColor.White;
        }

        // Update a single Book's properties
        public static async Task UpdateBook(
            int id,
            string? title,
            string? authorName,
            DateTime? releaseDate,
            int? quantity,
            decimal? price)
        {
            bool updated = await jsonHelper.Update(
                BooksList,
                id,
                title,
                authorName,
                releaseDate,
                quantity,
                price
            );

            if (updated)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nBook updated successfully!\n");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nBook with this ID was not found!\n");
            }

            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
