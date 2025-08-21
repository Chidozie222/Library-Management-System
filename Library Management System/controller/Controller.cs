using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library_Management_System.BookManagement;
using Library_Management_System.BorrowBookSystem;
using Library_Management_System.Dto;
using Library_Management_System.ReturnBorrowedBookSystem;
using Library_Management_System.UserManagementFeature;

namespace Library_Management_System.controller
{
    static public class Controller
    {

        static public void RunProgram()
        {
            Library_Management_System.BookManagement.BookManagement book = null;
            UserManagement user = null;


            while (true)
            {
                Console.WriteLine("1. Add book");
                Console.WriteLine("2. View all the books in the library");
                Console.WriteLine("3. search for book by Title");
                Console.WriteLine("4. search for book by Author");
                Console.WriteLine("5. search for book by Genre");
                Console.WriteLine("6. Add User");
                Console.WriteLine("7. View all the User");
                Console.WriteLine("8. Borrow Book");
                Console.WriteLine("9. Return Book");
                Console.WriteLine("10. Exit");
                int mainoutput = int.Parse(Console.ReadLine());

                string? Title;
                string? Author;
                string? Genre;
                string? MemberID;
                string? BookID;
                switch (mainoutput)
                {
                    case 1:
                        Console.WriteLine("Input the Title: ");
                        Title = Console.ReadLine();
                        Console.WriteLine("Input the Author: ");
                        Author = Console.ReadLine();
                        Console.WriteLine("Input the Genre: ");
                        Genre = Console.ReadLine();
                        if (Title! == null && Author! == null && Genre! == null)
                        {
                            Console.WriteLine("Please input the required information");
                        }
                        else
                        {
                            book = new Library_Management_System.BookManagement.BookManagement(Title!, Author!, Genre!);
                        }
                        break;
                    case 2:
                        if (book != null)
                        {
                            book?.GetAllBooks();
                        }
                        else
                        {
                            Console.WriteLine("Please add a book");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Input the Title: ");
                        Title = Console.ReadLine();
                        if (Title != null)
                        {
                            List<BookManagementTemplate> books = book.GetBookByTitle(Title.ToLower());
                            if (books.Count > 0)
                            {
                                for (int i = 0; i < books.Count; i++)
                                {
                                    Console.WriteLine($"The Name of Book: {books[i]?.Title}, ID: {books[i]?.BookID}");
                                }
                            }
                        }
                        break;
                    case 4:
                        Console.WriteLine("Input the Author: ");
                        Author = Console.ReadLine();
                        if (Author != null)
                        {
                            List<BookManagementTemplate> books = book.GetBookByAuthor(Author.ToLower());
                            if (books.Count > 0)
                            {
                                for (int i = 0; i < books.Count; i++)
                                {
                                    Console.WriteLine($"The Name of Book: {books[i]?.Title}, ID: {books[i]?.BookID}");
                                }
                            }
                        }
                        break;
                    case 5:
                        Console.WriteLine("Input the Genre: ");
                        Genre = Console.ReadLine();
                        if (Genre != null)
                        {
                            List<BookManagementTemplate> books = book.GetBookByGenre(Genre.ToLower());
                            if (books.Count > 0)
                            {
                                for (int i = 0; i < books.Count; i++)
                                {
                                    Console.WriteLine($"The Name of Book: {books[i]?.Title}, ID: {books[i]?.BookID}");
                                }
                            }
                        }
                        break;
                    case 6:
                        Console.WriteLine("Input the Name: ");
                        string? Name = Console.ReadLine();
                        Console.WriteLine("Input the Email: ");
                        string? Email = Console.ReadLine();
                        Console.WriteLine("Input the Phone Number: ");
                        string? PhoneNumber = Console.ReadLine();
                        if (Name != null && Email != null && PhoneNumber != null)
                        {
                            user = new UserManagement(Name, Email, PhoneNumber);
                        }
                        break;
                    case 7:
                        if (user != null)
                        {
                            user?.GetAllUser();
                        }
                        else
                        {
                            Console.WriteLine("Please add a user");
                        }
                        break;
                    case 8:
                        Console.WriteLine("Input the User ID");
                        MemberID = Console.ReadLine();
                        Console.WriteLine("Input the Book ID");
                        BookID = Console.ReadLine();
                        if (MemberID != null && BookID != null)
                        {
                            new BorrowBook(MemberID, BookID);
                        }
                        else
                        {
                            Console.WriteLine("Please Input the required Values");
                        }
                        break;
                    case 9:
                        Console.WriteLine("Input the User ID");
                        MemberID = Console.ReadLine();
                        Console.WriteLine("Input the Book ID");
                        BookID = Console.ReadLine();
                        if (MemberID != null && BookID != null)
                        {
                            new ReturnBorrowedBook(MemberID, BookID);
                        }
                        else
                        {
                            Console.WriteLine("Please Input the required Values");
                        }
                        break;
                    default:
                        Console.WriteLine("GoodBye");
                        return;
                }
            }
        }
        
    }
}