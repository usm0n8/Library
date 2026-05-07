using System;
using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.MapController;
[ApiController]
[Route("book")]

public class BookController
{
    BookService bookService = new();
    [HttpPost]
    public async Task<bool> AddBook(Book book)
    {
        return await bookService.AddBook(book);
    }

    [HttpGet]
    public async Task<List<Book>> GetBooks()
    {
        return await bookService.GetBooks();
    }

    [HttpGet("{id::int}")]
    public async Task<Book?> GetBookById(int id)
    {
        return await bookService.GetBookById(id);
    }

    [HttpPut("{id::int}")]
    public async Task<bool> UpdateBook(int id, Book book)
    {
        book.BookId = id;
        await bookService.UpdateBook(book);
        return true;
    }

    [HttpDelete("{id::int}")]
    public async Task<bool> DeleteBook(int id)
    {
        await bookService.DeletBook(id);
        return true;
    }
}
