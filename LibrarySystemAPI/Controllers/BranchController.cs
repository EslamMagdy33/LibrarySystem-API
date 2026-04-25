using LibrarySystemAPI.DTOs;
using LibrarySystemAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BranchController:ControllerBase
    {
        private readonly LibraryBranch _branch;

        public BranchController(LibraryBranch branch)
        {
            _branch = branch;
        }

        // Get/api/branch
        [HttpGet]
        public IActionResult GetBranchInfo()
        {
            var dto = new BranchDto
            {
                BranchId = _branch.BranchId,
                BranchName = _branch.BranchName,
                Address = _branch.Address,
                Phone = _branch.Phone,
                OpeningHours = _branch.OpeningHours,
                ManagerName = _branch.Manager.Name,
                TotalMembers = _branch.Members.Count,
                TotalCopies = _branch.Copies.Count
            };
            return Ok(dto);
        }
    }
}
