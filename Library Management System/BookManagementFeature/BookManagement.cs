using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library_Management_System.Dto;

namespace Library_Management_System.BookManagement
{
    public class BookManagement
    {
        public string BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public bool Availability { get; set; }

        static public List<BookManagement> bookManagements = new List<BookManagement>();

        static int idNumber = 0;

        static private string GenerateBookID()
        {
            idNumber++;
            string ID = $"B0{idNumber}";
            return ID;
        }

        public BookManagement(string Title, string Author, string Genre)
        {
            this.BookID = GenerateBookID();
            this.Title = Title.ToLower();
            this.Author = Author.ToLower();
            this.Genre = Genre.ToLower();
            this.Availability = true;


            if (string.IsNullOrWhiteSpace(this.Title) && string.IsNullOrWhiteSpace(this.Author))
            {
                Console.WriteLine("Please input the required Information");
            }
            else
            {
                bookManagements.Add(this);
                Console.WriteLine("Book Successfully added");
            }
        }

        public void GetAllBooks()
        {
            var data = bookManagements.Select(x =>
            new BookManagementTemplate
            (
                x.BookID,
                x.Title,
                x.Author,
                x.Genre,
                x.Availability
            )).ToList();

            for (int i = 0; i < data.Count; i++)
            {
                Console.WriteLine($"The Name of Book: {data[i]?.Title}, ID: {data[i]?.BookID}");
            }

        }

        public List<BookManagementTemplate> GetBookByTitle(string Title)
        {
            List<BookManagementTemplate> data = bookManagements
                .Where(x => x.Title == Title.ToLower()).Select(x =>
                new BookManagementTemplate
                (
                    x.BookID,
                    x.Title,
                    x.Author,
                    x.Genre,
                    x.Availability
                )).ToList();

            return data;
        }

        public List<BookManagementTemplate> GetBookByAuthor(string Author)
        {
            List<BookManagementTemplate> data = bookManagements
                .Where(x => x.Author == Author.ToLower()).Select(x =>
                new BookManagementTemplate
                (
                    x.BookID,
                    x.Title,
                    x.Author,
                    x.Genre,
                    x.Availability
                )).ToList();

            return data;
        }

        public List<BookManagementTemplate> GetBookByGenre(string Genre)
        {
            List<BookManagementTemplate> data = bookManagements
                .Where(x => x.Genre == Genre.ToLower()).Select(x =>
                new BookManagementTemplate
                (
                    x.BookID,
                    x.Title,
                    x.Author,
                    x.Genre,
                    x.Availability
                )).ToList();

            return data;
        }
    }
}