using LibrarySystemAPI.DTOs;
using LibrarySystemAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CopiesController:ControllerBase
    {
        private readonly LibraryBranch _branch;

        public CopiesController(LibraryBranch branch)
        {
            _branch = branch;
        }
        // GET /api/copies
        [HttpGet]
        public IActionResult GetAllCopies()
        {
            var copies = _branch.Copies
                .Select(c => new BookCopyDto
                {
                    CopyId = c.CopyId,
                    Title = c.Book.Title,
                    AuthorName = c.Book.AuthorName,
                    Condition = c.Condition,
                    Status = c.Status.ToString()
                })
                .ToList();

            return Ok(copies);
        }
        // GET /api/copies/available
        [HttpGet("available")]
        public IActionResult GetAvailableCopies()
        {
            var copies = _branch.GetAvailableCopies()
                .Select(c => new BookCopyDto
                {
                    CopyId = c.CopyId,
                    Title = c.Book.Title,
                    AuthorName = c.Book.AuthorName,
                    Condition = c.Condition,
                    Status = c.Status.ToString()
                })
                .ToList();

            return Ok(copies);
        }
    }
}
