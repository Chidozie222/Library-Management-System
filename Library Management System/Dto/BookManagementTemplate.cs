using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Library_Management_System.Dto
{
    public record class BookManagementTemplate (string BookID, string Title, string Author, string Genre, bool Availability) {}
}