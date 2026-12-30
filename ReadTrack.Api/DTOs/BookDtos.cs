using System.ComponentModel.DataAnnotations;
using ReadTrack.Api.Models;

namespace ReadTrack.Api.DTOs;

public class CreateBookDto
{
    [Required(ErrorMessage = "Title is required")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required")]
    [MaxLength(100, ErrorMessage = "Author cannot exceed 100 characters")]
    public string Author { get; set; } = string.Empty;

    [Range(1, 10000, ErrorMessage = "TotalPages must be between 1 and 10000")]
    public int TotalPages { get; set; }
}

public class UpdateBookDto
{
    [Range(0, 10000, ErrorMessage = "CurrentPage must be between 0 and 10000")]
    public int CurrentPage { get; set; }

    public ReadingStatus ReadingStatus { get; set; }
}

public class BookResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    
    public double ProgressPercentage { get; set; }

    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}