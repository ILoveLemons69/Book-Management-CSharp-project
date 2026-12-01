using ConsoleApp1.Interfaces;
using ConsoleApp1.Models;
using System.Text.Json;

namespace ConsoleApp1.Helpers
{
    internal class JsonHelper : IStorage<Books>
    {
        private static readonly string Path = BookManager.ProjectPath;

        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
        };
        // here books are saved
        public async Task Save(SortedList<int, Books> books)
        {
            string json = JsonSerializer.Serialize(books, Options);

            await File.WriteAllTextAsync(BookManager.ProjectPath, json);
        }

        // here the books are loaded
        public async Task<SortedList<int, Books>> Load()
        {
            if (!File.Exists(Path))
            {
                return new SortedList<int, Books>();
            }

            string json = await File.ReadAllTextAsync(Path);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new SortedList<int, Books>();
            }

            SortedList<int, Books> books = JsonSerializer.Deserialize<SortedList<int, Books>>(json, Options)
                ?? new SortedList<int, Books>();

            Books.IdCounter = books.Count > 0 ? books.Keys.Max() : 0;

            return books;
        }

        // here we can delete a book
        public async Task<bool> Delete(
            SortedList<int, Books> books, int id)
        {
            if (!books.Remove(id))
            {
                return false;
            }

            await Save(books);

            return true;
        }

        // here we can clear all the books
        public async Task<bool> ClearFile()
        {
            await File.WriteAllTextAsync(Path, string.Empty);
            return true;
        }

        // here we can update a book
        public async Task<bool> Update(
            SortedList<int, Books> books,
            int id,
            string? title,
            string? authorName,
            DateTime? releaseDate,
            int? quantity,
            decimal? price)
        {
            if (!books.TryGetValue(id, out Books? book))
            {
                return false;
            }

            if (title != null)
                book.Title = title;

            if (authorName != null)
                book.AuthorName = authorName;

            if (releaseDate.HasValue)
                book.ReleaseDate = releaseDate.Value;

            if (quantity.HasValue)
                book.Quantity = quantity.Value;

            if (price.HasValue)
                book.Price = price.Value;

            await Save(books);

            return true;
        }
    }
}
