namespace ReadTrack.Api.Models;


public enum ReadingStatus
{
    WantToRead,
    Reading,
    Completed,
}
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    
    public ReadingStatus ReadingStatus { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}