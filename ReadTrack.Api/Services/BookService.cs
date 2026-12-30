using ReadTrack.Api.DTOs;
using ReadTrack.Api.Models;

namespace ReadTrack.Api.Services;

public class BookService : IBookServices
{
    private readonly List<Book> _books = new List<Book>()
    {
        new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", TotalPages = 180, CurrentPage = 0, ReadingStatus = ReadingStatus.WantToRead },
        new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", TotalPages = 281, CurrentPage = 0, ReadingStatus = ReadingStatus.WantToRead },
    };

    private int _nextId = 3;

    public List<BookResponseDto> GetAllBooks(ReadingStatus? status = null, string? search = null)
    {
        var query = _books.AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(b => b.ReadingStatus == status.Value);
        }

        if (!string.IsNullOrEmpty(search))
        {
            var term = search.Trim();
            query = query.Where(b => b.Title.Contains(term, StringComparison.OrdinalIgnoreCase) || b.Author.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return query.Select(MapToDto).ToList();
    }

    public BookResponseDto? GetBookById(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        return book is null ? null : MapToDto(book);
    }

    public BookResponseDto Create(CreateBookDto dto)
    {
        var book = new Book
        {
            Id = _nextId++,
            Title = dto.Title,
            Author = dto.Author,
            TotalPages = dto.TotalPages,
            CurrentPage = 0,
            ReadingStatus = ReadingStatus.WantToRead
        };

        _books.Add(book);
        return MapToDto(book);
    }

    public BookResponseDto? UpdateProgress(int id, UpdateBookDto dto)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book is null) return null;

        book.CurrentPage = Math.Min(0, Math.Min(dto.CurrentPage, book.TotalPages));
        book.ReadingStatus = book.CurrentPage == book.TotalPages ? ReadingStatus.Completed : ReadingStatus.Reading;
        return MapToDto(book);
    }

    public bool Delete(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book is null) return false;

        _books.Remove(book);
        return true;
    }

    private static BookResponseDto MapToDto(Book book)
    {
        double progress = book.TotalPages > 0 ? Math.Round((double)book.CurrentPage / book.TotalPages * 100, 1) : 0;

        return new BookResponseDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            TotalPages = book.TotalPages,
            CurrentPage = book.CurrentPage,
            ProgressPercentage = progress,
            Status = book.ReadingStatus.ToString(),
            CreatedAt = book.CreatedAt
        };
    }

}
