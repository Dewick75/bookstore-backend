using BookManagementApi.DTOs;
using BookManagementApi.Models;

namespace BookManagementApi.Services;

public interface IBookService
{
    Task<IEnumerable<Book>> GetAllBooksAsync();
    Task<Book?> GetBookByIdAsync(int id);
    Task<Book> CreateBookAsync(CreateBookDto dto);
    Task<Book?> UpdateBookAsync(int id, UpdateBookDto dto);
    Task<bool> DeleteBookAsync(int id);
}