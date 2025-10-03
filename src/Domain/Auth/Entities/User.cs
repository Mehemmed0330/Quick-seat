using System.ComponentModel.DataAnnotations.Schema;
using AtomCore.UniqueCodeGenerator;
using Microsoft.EntityFrameworkCore;


namespace Domain.Auth.Entities;
[Table("Users", Schema = "auth")]
[Index(nameof(Email), IsUnique = true)]
[Index(nameof(PhoneNumber), IsUnique = true)]
public class User : BaseEntity, ICreateable, IUpdateable
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public byte[] PasswordSalt { get; set; }
    public byte[] PasswordHash { get; set; }
    public string? PhoneNumber { get; set; }
    public string ProfileImageToken { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
    public static User ForCreate(string firstName, string lastName, string email,string phoneNumber, byte[] passwordHash,
        byte[] passwordSalt)
    {
        return new()
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PhoneNumber = phoneNumber,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt,
            ProfileImageToken = "Default"
        };
    }
    public void UpdatePassword(byte[] passwordHash, byte[] passwordSalt)
    {
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
    }
}
