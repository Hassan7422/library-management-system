namespace LMS.ViewModel
{
    public class BookUserViewModel
    {
        public int Id { get; set; }
        public string UserFirst { get; set; } = null!;
        public string UserLast { get; set; } = null!;
        public string UserImage { get; set; } = null!;
        public string BookName { get; set; } = null!;
        public DateTime ReserveDate { get; set; }
        public DateTime DueDate { get; set; }
        public string NationalID { get; set; } = null!;
    }
}
