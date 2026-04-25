using LibrarySystemAPI.DTOs;
using LibrarySystemAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BorrowController:ControllerBase
    {
        private readonly LibraryBranch _branch;

        public BorrowController(LibraryBranch branch)
        {
            _branch = branch;
        }
        // POST /api/borrow
        [HttpPost]
        public IActionResult BorrowBook([FromBody] BorrowRequestDto request)
        {
            var member = _branch.FindMember(request.MemberId);
            var copy = _branch.FindCopy(request.CopyId);

            copy.Boorrow(member);
            var response = new BorrowResponseDto
            {
                CopyId = copy.CopyId,
                BookTitle = copy.Book.Title,
                BorrowedBy = member.Name,
                DueDate = copy.ActiveTransaction!.DueDate.ToString("dd/MM/yyyy")
            };
            return Ok(response);

        }
        // POST /api/borrow/return/{copyId}
        [HttpPost("return/{copyId}")]
        public IActionResult ReturnBook(string copyId)
        {
            var copy = _branch.FindCopy(copyId);
            decimal fine = copy.Return();

            var response = new ReturnResponseDto
            {
                CopyId = copy.CopyId,
                BookTitle = copy.Book.Title,
                IsLate = fine > 0,
                Fine = fine,
                Message = fine > 0 ? $"Late return fine: {fine:F2} EGP" : "Returned on time. No fine."
            };

            return Ok(response);
            
        }
        // GET /api/borrow/history/{memberId}
        [HttpGet("history/{memberId}")]
        public IActionResult GetHistory(string memberId)
        {
            var member = _branch.FindMember(memberId);

            if (!member.Transactions.Any())
                return Ok(new { message = "No borrowing history found.", transactions = new List<TransactionDto>() });

            var history = member.Transactions
                .Select(t => new TransactionDto
                {
                    TransactionId = t.TransactionId,
                    BookTitle = t.BookCopy.Book.Title,
                    CopyId = t.BookCopy.CopyId,
                    BorrowDate = t.BorrowDate.ToString("dd/MM/yyyy"),
                    DueDate = t.DueDate.ToString("dd/MM/yyyy"),
                    ReturnDate = t.ReturnDate?.ToString("dd/MM/yyyy") ?? "Not returned yet",
                    Status = t.IsReturned() ? "Returned" : "Active",
                    Fine = t.CalculateFine()
                }).ToList();
            return Ok(history);
        }
    }
}
