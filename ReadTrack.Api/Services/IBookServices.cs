using ReadTrack.Api.DTOs;
using ReadTrack.Api.Models;

namespace ReadTrack.Api.Services;

public interface IBookServices
{
    List<BookResponseDto> GetAllBooks(ReadingStatus? status = null, string? search = null);
    BookResponseDto? GetBookById(int id);
    BookResponseDto Create(CreateBookDto dto);
    BookResponseDto? UpdateProgress(int id, UpdateBookDto dto);
    bool Delete (int id);
}