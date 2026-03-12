using BookManagementApi.DTOs;
using BookManagementApi.Models;
using BookManagementApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookManagementApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookController : ControllerBase
{
    private readonly IBookService _service;

    public BookController(IBookService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetAll()
    {
        return Ok(await _service.GetAllBooksAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetById(int id)
    {
        var book = await _service.GetBookByIdAsync(id);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<Book>> Create([FromBody] CreateBookDto dto)
    {
        Console.WriteLine($"Received POST request for book: Title={dto.Title}, Author={dto.Author}");
        var book = await _service.CreateBookAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Book>> Update(int id, [FromBody] UpdateBookDto dto)
    {
        var book = await _service.UpdateBookAsync(id, dto);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteBookAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}