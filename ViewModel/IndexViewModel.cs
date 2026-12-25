using LMS.Models;

namespace LMS.ViewModel
{
    public class IndexViewModel
    {
        public string usrid { get; set; } = null!;
        public ICollection<Book> Books { get; set; } = null!;
    }
}
