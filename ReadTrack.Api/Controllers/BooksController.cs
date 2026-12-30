using Microsoft.AspNetCore.Mvc;
using ReadTrack.Api.DTOs;
using ReadTrack.Api.Services;
using ReadTrack.Api.Models;


namespace ReadTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookServices? _bookService;

    public BooksController(IBookServices bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public ActionResult<List<BookResponseDto>> GetAll([FromQuery] ReadingStatus? status = null, [FromQuery] string? search = null)
    {
        return Ok(_bookService?.GetAllBooks(status, search));
    }

    [HttpGet("{id:int}")]
    public ActionResult<BookResponseDto> GetById(int id)
    {
        var book = _bookService?.GetBookById(id);
        if (book == null)
        {
            return NotFound(new {message = $"Book with ID {id} not found."});
        }
        return Ok(book);
    }

    [HttpPost]
    public ActionResult<BookResponseDto> Create(CreateBookDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var createdBook = _bookService?.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = createdBook?.Id }, createdBook);
    }

    [HttpPut("{id:int}/progress")]
    public ActionResult<BookResponseDto> UpdateProgress(int id, UpdateBookDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updated = _bookService?.UpdateProgress(id, dto);
        if (updated == null)
        {
            return NotFound(new {message = $"Book with ID {id} not found."});
        }
        return Ok(updated);
    }
}