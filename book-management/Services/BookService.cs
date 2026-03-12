using BookManagementApi.DTOs;
using BookManagementApi.Models;
using BookManagementApi.Repositories;

namespace BookManagementApi.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repository;

    public BookService(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Book>> GetAllBooksAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Book> CreateBookAsync(CreateBookDto dto)
    {
        Console.WriteLine($"BookService: CreateBookAsync called. DTO mapping: Title='{dto.Title}'.");

        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Isbn = dto.Isbn,
            PublicationDate = dto.PublicationDate
        };
        return await _repository.AddAsync(book);
    }

    public async Task<Book?> UpdateBookAsync(int id, UpdateBookDto dto)
    {
        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Isbn = dto.Isbn,
            PublicationDate = dto.PublicationDate
        };
        return await _repository.UpdateAsync(id, book);
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}