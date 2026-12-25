using LMS.Models; 
namespace LMS.ViewModel
{
    public class DetailsViewModel
    {
        public  Book book { get; set; } = null!;
        public IEnumerable<Book> AuthorBooks { get; set; } = null!;

    }
}
