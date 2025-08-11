namespace Application.DTOs
{
    public class CalendarDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly Date { get; set; }
        public int Type { get; set; }
    }
}


//namespace Application.DTOs
//{
//    public class CalendarDto
//    {
//        public int Id { get; set; }
//        public string Name { get; set; }
//        public DateOnly FromDate { get; set; }
//        public DateOnly ToDate { get; set; }
//        public int Type { get; set; }
//    }
//}