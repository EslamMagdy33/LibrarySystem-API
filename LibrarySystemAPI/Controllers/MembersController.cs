using LibrarySystemAPI.DTOs;
using LibrarySystemAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController:ControllerBase
    {
        private readonly LibraryBranch _branch;

        public MembersController(LibraryBranch branch)
        {
            _branch = branch;
        }
        // GET /api/members
        [HttpGet]
        public IActionResult GetAllMembers()
        {
            var members = _branch.Members.Select(m => new MemberDto
            {
                MembershipId = m.MembershipId,
                Name = m.Name,
                Phone = m.Phone,
                Email = m.Email ?? "N/A",
                MembershipDate = m.MembershipDate?.ToString("dd/MM/yyyy") ?? "N/A",
                TotalBorrows = m.Transactions.Count
            }).ToList();

            return Ok(members);
        }
        // GET /api/members/{id}
        [HttpGet("{id}")]
        public IActionResult GetMember(string id)
        {
            var m = _branch.FindMember(id);
            var dto = new MemberDto
            {
                MembershipId = m.MembershipId,
                Name = m.Name,
                Phone = m.Phone,
                Email = m.Email ?? "N/A",
                MembershipDate = m.MembershipDate?.ToString("dd/MM/yyyy") ?? "N/A",
                TotalBorrows = m.Transactions.Count
            };
            return Ok(dto);
        }

        // POST /api/members
        [HttpPost]
        public IActionResult RegisterMember([FromBody]RegisterMemberDto requst)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(requst.Name))
                return BadRequest("Name is required");
            if (!requst.Phone.Any(char.IsDigit))
                return BadRequest("Phone number must contain at least one digit.");
            if (!requst.Email.Contains('@') || !requst.Email.Contains('.'))
                return BadRequest("Invalid email format. Must contain '@' and '.'.");
            var member = _branch.RegisterMember(requst.Name,
                DateOnly.FromDateTime(DateTime.Today),
                requst.Email, requst.Phone, DateOnly.FromDateTime(DateTime.Today));
            var dto = new MemberDto
            {
                MembershipId = member.MembershipId,
                Name = member.Name,
                Phone = member.Phone,
                Email = member.Email ?? "N/A",
                MembershipDate = member.MembershipDate?.ToString("dd/MM/yyyy") ?? "N/A",
                TotalBorrows = 0
            };
            return Created($"/api/members/{member.MembershipId}", dto);
        }
    }
}
