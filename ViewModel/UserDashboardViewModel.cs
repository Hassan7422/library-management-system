using LMS.Models;

namespace LMS.ViewModel
{
    public class UserDashboardViewModel
    {
        public string Id { get; set; } = null!;
        public List<BookUser> Books { get; set; } = null!;
        public string Image { get; set; } = null!;
        public string firstname { get; set; } = null!;
        public string lastname { get; set; } = null!;

    }
}
