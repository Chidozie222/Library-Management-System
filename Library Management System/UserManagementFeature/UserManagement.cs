using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library_Management_System.BookManagement;
using Library_Management_System.Dto;

namespace Library_Management_System.UserManagementFeature
{
    public class UserManagement
    {
        public string MemberID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public List<string> BorrowedBooks { get; set; }

        static public List<UserManagement> userManagements = new List<UserManagement>();

        static int idNumber = 0;

        static private string GenerateBookID()
        {
            idNumber++;
            string ID = $"U0{idNumber}";
            return ID;
        }

        public UserManagement(string Name, string Email, string PhoneNumber)
        {
            this.MemberID = GenerateBookID();
            this.Name = Name.ToLower();
            this.Email = Email.ToLower();
            this.PhoneNumber = PhoneNumber.ToLower();
            this.BorrowedBooks = [];

            if (string.IsNullOrWhiteSpace(this.Name) && string.IsNullOrWhiteSpace(this.Email))
            {
                Console.WriteLine("Please input the required Information");
            }
            else
            {
                userManagements.Add(this);
                Console.WriteLine("User Successfully added");
            }
        }

        public string GetBookByID(string ID)
        {
            var bookName = BookManagement.BookManagement.bookManagements.FirstOrDefault(y => y.BookID == ID);

            return bookName?.Title ?? "";
        }

        public void GetAllUser()
        {
            var data = userManagements.Select(x => new UserManagementTemplate(
                x.MemberID,
                x.Name,
                x.Email,
                x.PhoneNumber,
                x.BorrowedBooks
            )).ToList();


            for (int i = 0; i < data.Count; i++)
            {
                if (data[i]?.BorrowedBooks.Count == 0)
                {
                    Console.WriteLine($"Name: {data[i]?.Name}");
                }
                for (int j = 0; j < data[i]?.BorrowedBooks.Count; j++)
                {
                    Console.WriteLine($"Name: {data[i]?.Name}, Book Borrowed: {GetBookByID(data[i]?.BorrowedBooks[j]!)}");
                }
            }
        }

    }
}