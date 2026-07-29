using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceDB_Task.Model;
[PrimaryKey(nameof(UserId ), nameof(PhoneNum ))]

public class UserPhoneNum
{
    [ForeignKey(("User"))]
    public int UserId { get; set; }
    public User User { get; set; }
    
    public int PhoneNum { get; set; }
}