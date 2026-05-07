using System;
using System.Runtime.InteropServices;
using Dapper;
using Domain;

namespace Infrastructure;

public class BookService
{
    DataContext context = new();
    public async Task<bool> AddBook(Book book)
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        if (string.IsNullOrWhiteSpace(book.Title))
        {
            System.Console.WriteLine("Tittle is requared");
            return false;
        }
        else if (string.IsNullOrWhiteSpace(book.Genre))
        {
            System.Console.WriteLine("Genre is requared");
            return false;
        }

        var query = $@"insert into books(Title, Genre, PublicationYear, TotalCopies, AvailableCopies)
                        values(@Title, @Genre, @PublicationYear, @TotalCopies, @AvailableCopies)";
        var a = await conn.ExecuteAsync(query, book);
        if (a <= 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<List<Book>> GetBooks()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = "select * from books";
        var a = await conn.QueryAsync<Book>(query);
        return a.ToList();
    }

    public async Task<Book?> GetBookById(int id)
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var checking = "select * from books where bookid = id";
        var exists = await conn.ExecuteAsync(checking, new { id });
        if (exists == 0)
        {
            System.Console.WriteLine("Book is not found");
            return null;
        }

        var query = "select * from books where bookid = @id";
        return await conn.QueryFirstOrDefaultAsync<Book>(query, new { id });
    }

    public async Task<bool> UpdateBook(Book book)
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        if (string.IsNullOrWhiteSpace(book.Genre))
        {
            System.Console.WriteLine("Genre is requared");
            return false;
        }
        else if (string.IsNullOrWhiteSpace(book.Title))
        {
            System.Console.WriteLine("Tittle is requared");
            return false;
        }

        var checking = "select * from books where bookid = @id";
        var exists = await conn.ExecuteAsync(checking, new { id = book.BookId });
        if (exists == 0)
        {
            System.Console.WriteLine("book is not found");
            return false;
        }

        var query = $@"update books set Title = @Title, Genre = @Genre, PublicationYear = @PublicationYear, TotalCopies = @TotalCopies, AvailableCopies = @AvailableCopies
                        where bookid = @id";
        var a = await conn.ExecuteAsync(query, new { id = book.BookId });

        if(a != 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<bool> DeletBook(int id)
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var checking = "select * from books where bookid = @id";
        var exists = await conn.ExecuteAsync(checking, new {id});
        if(exists == 0)
        {
            System.Console.WriteLine("Book is not found");
            return false;
        }

        var query = "delete from books where bookid = @id";
        var a = await conn.ExecuteAsync(query, new {id});
        if(a != 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
