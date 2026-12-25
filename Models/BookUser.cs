using System.ComponentModel.DataAnnotations;

namespace LMS.Models
{
    public class BookUser
    {
        [Key]
        public int Id { get; set; }
        public DateTime ReserveDate { get; set; }

        public DateTime DueDate { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd MMMM}")]
        public DateTime? ReturnDate { get; set; }
        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
    }
}
