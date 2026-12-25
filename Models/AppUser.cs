using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace LMS.Models
{  
    public class AppUser: IdentityUser
    {
        [Key]
        public string NationalID { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Image {  get; set; }
        public string Address { get; set; } = null!;
        public DateTime BitrthDate { get; set; }
        public bool? Penalty { get; set; }
        public ICollection<BookUser>? BookUsers { get; set; }

    }
}
