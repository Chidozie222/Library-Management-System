using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library_Management_System.UserManagementFeature;

namespace Library_Management_System.ReturnBorrowedBookSystem
{
    public class ReturnBorrowedBook
    {
        public string MemberID { get; set; }
        public string BookID { get; set; }

        public ReturnBorrowedBook(string MemberID, string BookID)
        {
            this.MemberID = MemberID;
            this.BookID = BookID;
            var user = UserManagement.userManagements.FirstOrDefault(x => x.MemberID == this.MemberID);
            var book = BookManagement.BookManagement.bookManagements.FirstOrDefault(x => x.BookID == this.BookID);

            if (string.IsNullOrWhiteSpace(user?.Name) && string.IsNullOrWhiteSpace(book?.Title))
            {
                Console.WriteLine("Book or User does not exist");
            }
            else
            {
                if (!book.Availability)
                {
                    book.Availability = true;
                    user?.BorrowedBooks.Remove(book.BookID);

                    Console.WriteLine("The book has successfully been returned");
                }
                else
                {
                    Console.WriteLine("You did not borrow this book");
                }
            }
        }
    }
}