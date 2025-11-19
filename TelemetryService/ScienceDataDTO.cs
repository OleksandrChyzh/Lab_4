namespace LibraryTelemetryService
{
    public class UserActivityDTO
    {
        public decimal ReadingProgress { get; set; } 
        public decimal RatingGiven { get; set; } 
        public double SessionDuration { get; set; } 
        public BookDTO Book { get; set; } = null!;
    }

    public class BookDTO
    {
        public string Title { get; set; } = null!;
        public string Genre { get; set; } = null!;
        public string Author { get; set; } = null!;
    }
}
