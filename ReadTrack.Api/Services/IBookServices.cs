using ReadTrack.Api.DTOs;

namespace ReadTrack.Api.Services;

public interface IBookServices
{
    List<BookResponseDto> GetAllBooks();
    BookResponseDto? GetBookById(int id);
    BookResponseDto Create(CreateBookDto dto);
    BookResponseDto? UpdateProgress(int id, UpdateBookDto dto);
    bool Delete (int id);
}