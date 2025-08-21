using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Library_Management_System.Dto
{
    public record class UserManagementTemplate(
        string MemberID,
        string Name,
        string Email,
        string PhoneNumber,
        List<string> BorrowedBooks
    )
    {
        
    }
}