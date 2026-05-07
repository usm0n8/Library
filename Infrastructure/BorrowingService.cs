using System;
using Dapper;
using Domain;

namespace Infrastructure;

public class BorrowingService
{
    readonly DataContext context = new();

    public async Task<List<Book>> GetAvailableCopies()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select bookid, title, genre, AvailableCopies from books
                        where AvailableCopies > 0";
        var a = await conn.QueryAsync<Book>(query);
        return a.ToList();
    }

    public async Task<Book?> GetMaxBorrowedBook()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select b.*, count(bor.bookid)
                        from books b
                        join borrowings bor on b.bookid = bor.bookid
                        group by b.bookid
                        order by count(bor.bookid) desc
                        limit 1";
        return await conn.QuerySingleOrDefaultAsync<Book>(query);
    }

    public async Task<int> GetBorrowedBook()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select count(*) from borrowings
                        where ReturnDate is null";
        return await conn.ExecuteScalarAsync<int>(query);
    }

    public async Task<decimal> GetAverageOfFine()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = "select avg(fine) from borrowings";
        return await conn.ExecuteScalarAsync<decimal>(query);
    }

    public async Task<List<Book>> GetBorrowedBookNow()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select * from books
                        where bookid in (
                            select bookid from borrowings
                            where ReturnDate is null
                        )";
        var a = await conn.QueryAsync<Book>(query);
        return a.ToList();
    }

    public async Task<List<Book>> GetNotAvailableBook()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select * from books where AvailableCopies = 0";
        var a = await conn.QueryAsync<Book>(query);
        return a.ToList();
    }

    public async Task<int> GetNonBorrowedBook()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select count(*) from borrowings
                        where bookid not in (
                            select bookid from borrowings
                        )";
        return await conn.ExecuteScalarAsync<int>(query);
    }

    public async Task<int> GetNotReturnedMember()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select count(*) from members
                        where memberid in (
	                        select memberid from borrowings
	                        where ReturnDate is null
                        )";
        return await conn.ExecuteScalarAsync<int>(query);
    }

    public async Task<Book?> GetMaxGenre()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select count(genre), genre from books
                        group by genre
                        order by count(genre) desc
                        limit 1";
        return await conn.QuerySingleOrDefaultAsync<Book>(query);
    }

    public async Task<Members?> GetFirstLateMember()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select * from members
                        where memberid in (
	                        select memberid from borrowings
                            where DueDate < ReturnDate
	                        order by ReturnDate
	                        limit 1
                        )";
        return await conn.QueryFirstOrDefaultAsync<Members>(query);
    }

    public async Task<List<Members>> GetTopFiveMembers()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select m.memberid, m.fullname, count(b.memberid)
                        from members m 
                        join borrowings b on b.memberid = m.memberid
                        group by m.memberid, b.memberid
                        order by count(b.memberid)
                        limit 5";
        var a = await conn.QueryAsync<Members>(query);
        return a.ToList();
    }

    public async Task<List<Book>> GetBookBorrowedMoreFive()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select * from books
                        where bookid in (
	                        select count(bookid) from borrowings
	                        group by bookid
	                        having count(bookid) > 5
                        )";
        var a = await conn.QueryAsync<Book>(query);
        return a.ToList();
    }

    public async Task<decimal> GetSumOfFine()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = "select sum(fine) from borrowings";
        return await conn.ExecuteScalarAsync<decimal>(query);
    }

    public async Task<int> GetCountOfLateBook()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select count(*) from borrowings
                        where DueDate < ReturnDate";
        return await conn.ExecuteScalarAsync<int>(query);
    }

    public async Task<List<Members>> GetMemberWithFine()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select * from members
                        where memberid in (
	                        select memberid from borrowings
	                        where fine > 0
                        )";
        var a = await conn.QueryAsync<Members>(query);
        return a.ToList();
    }
}
