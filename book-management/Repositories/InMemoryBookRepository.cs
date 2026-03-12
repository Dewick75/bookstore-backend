using BookManagementApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BookManagementApi.Repositories;

public class InMemoryBookRepository : IBookRepository
{
    private static List<Book> _books = new();
    private static int _nextId = 1;

    public InMemoryBookRepository()
    {
        Console.WriteLine("InMemoryBookRepository: Initialized with static members. Current _nextId:", _nextId);
    }

    public Task<IEnumerable<Book>> GetAllAsync()
    {
        Console.WriteLine($"InMemoryBookRepository: GetAllAsync called. Returning {_books.Count} books.");
        return Task.FromResult<IEnumerable<Book>>(_books);
    }

    public Task<Book?> GetByIdAsync(int id)
    {
        Console.WriteLine($"InMemoryBookRepository: GetByIdAsync called for ID: {id}.");
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book is null)
        {
            Console.WriteLine($"InMemoryBookRepository: Book with ID {id} not found in the static list.");
        }
        else
        {
            Console.WriteLine($"InMemoryBookRepository: Found book ID: {book.Id}, Title: {book.Title}.");
        }
        return Task.FromResult(book);
    }

    public Task<Book> AddAsync(Book book)
    {
        Console.WriteLine($"InMemoryBookRepository: AddAsync called. Book to add: Title='{book.Title}'. Current _nextId will be {_nextId}.");

        book.Id = _nextId++;
        Console.WriteLine($"InMemoryBookRepository: Assigned new ID {book.Id} to the book.");

        _books.Add(book);
        Console.WriteLine($"InMemoryBookRepository: Book added. Total books in static list: {_books.Count}.");
        return Task.FromResult(book);
    }

    public Task<Book?> UpdateAsync(int id, Book updatedBook)
    {
        Console.WriteLine($"InMemoryBookRepository: UpdateAsync called for ID: {id}. Book to update with: Title='{updatedBook.Title}'. Current book count: {_books.Count}.");
        var existingBook = _books.FirstOrDefault(b => b.Id == id);

        if (existingBook == null)
        {
            Console.WriteLine($"InMemoryBookRepository: Book with ID {id} not found for update in static list.");
            return Task.FromResult<Book?>(null);
        }

        existingBook.Title = updatedBook.Title;
        existingBook.Author = updatedBook.Author;
        existingBook.Isbn = updatedBook.Isbn;
        existingBook.PublicationDate = updatedBook.PublicationDate;

        Console.WriteLine($"InMemoryBookRepository: Book ID {id} updated successfully in static list. New Title: '{existingBook.Title}'.");
        return Task.FromResult<Book?>(existingBook);
    }

    public Task<bool> DeleteAsync(int id)
    {
        Console.WriteLine($"InMemoryBookRepository: DeleteAsync called for ID: {id}. Current book count: {_books.Count}.");
        var bookToRemove = _books.FirstOrDefault(b => b.Id == id);

        if (bookToRemove == null)
        {
            Console.WriteLine($"InMemoryBookRepository: Book with ID {id} not found for deletion in static list.");
            return Task.FromResult(false);
        }

        _books.Remove(bookToRemove);
        Console.WriteLine($"InMemoryBookRepository: Book ID {id} removed from static list. Total books remaining: {_books.Count}.");
        return Task.FromResult(true);
    }
}