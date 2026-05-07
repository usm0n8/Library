using Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Domain;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowingController : ControllerBase
{
    private readonly BorrowingService _service = new();

    [HttpGet("available-copies")]
    public async Task<List<Book>> GetAvailableCopies()
    {
        return await _service.GetAvailableCopies();
    }

    [HttpGet("max-borrowed-book")]
    public async Task<Book?> GetMaxBorrowedBook()
    {
        return await _service.GetMaxBorrowedBook();
    }

    [HttpGet("borrowed-books-count")]
    public async Task<int> GetBorrowedBook()
    {
        return await _service.GetBorrowedBook();
    }

    [HttpGet("average-fine")]
    public async Task<decimal> GetAverageOfFine()
    {
        return await _service.GetAverageOfFine();
    }

    [HttpGet("borrowed-now")]
    public async Task<List<Book>> GetBorrowedBookNow()
    {
        return await _service.GetBorrowedBookNow();
    }

    [HttpGet("not-available-books")]
    public async Task<List<Book>> GetNotAvailableBook()
    {
        return await _service.GetNotAvailableBook();
    }

    [HttpGet("non-borrowed-books")]
    public async Task<int> GetNonBorrowedBook()
    {
        return await _service.GetNonBorrowedBook();
    }

    [HttpGet("not-returned-members")]
    public async Task<int> GetNotReturnedMember()
    {
        return await _service.GetNotReturnedMember();
    }

    [HttpGet("max-genre")]
    public async Task<Book?> GetMaxGenre()
    {
        return await _service.GetMaxGenre();
    }

    [HttpGet("first-late-member")]
    public async Task<Members?> GetFirstLateMember()
    {
        return await _service.GetFirstLateMember();
    }

    [HttpGet("top-five-members")]
    public async Task<List<Members>> GetTopFiveMembers()
    {
        return await _service.GetTopFiveMembers();
    }

    [HttpGet("books-borrowed-more-than-five")]
    public async Task<List<Book>> GetBookBorrowedMoreFive()
    {
        return await _service.GetBookBorrowedMoreFive();
    }

    [HttpGet("sum-of-fines")]
    public async Task<decimal> GetSumOfFine()
    {
        return await _service.GetSumOfFine();
    }

    [HttpGet("late-books-count")]
    public async Task<int> GetCountOfLateBook()
    {
        return await _service.GetCountOfLateBook();
    }

    [HttpGet("members-with-fines")]
    public async Task<List<Members>> GetMemberWithFine()
    {
        return await _service.GetMemberWithFine();
    }
}