using System.Globalization;

namespace ConsoleApp1.Models
{
    internal class Books
    {
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        public string Title { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public static int IdCounter { get; set; } = 0;
        public bool Saving { get; set; } = true;

        public Books()
        {

        }

        public Books(
            string title,
            string authorName,
            DateTime releaseDate,
            int quantity,
            decimal price)
        {
            IdCounter++;
            Id = IdCounter;

            Title = title;
            AuthorName = authorName;
            ReleaseDate = releaseDate;
            Quantity = quantity;
            Price = price;

            BookManager.BooksList.Add(Id, this);
        }

        public override string ToString()
        {
            return $"\n[{Id}] {Title} - {AuthorName}, " +
                   $"released in {ReleaseDate:yyyy/MM/dd}, " +
                   $"Quantity: {Quantity}, Price: {Price:C}\n";
        }
    }
}