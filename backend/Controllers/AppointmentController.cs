using backend.Dto;
using backend.Entities;
using backend.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    public class AppointmentController(IBranchService branchService) : BaseApiController
    {
        // Branch endpoints will go here
        [HttpPost("branch")]
        public async Task<ActionResult> AddBranch(BranchDto branchDto)
        {
            var branch = new Branch
            {
                BranchName = branchDto.BranchName,
                Address = branchDto.Address,
                Description = branchDto.Description
            };

            var branchToReturn = await branchService.AddBranch(branch);

            if (branchToReturn != null) return Ok(branchToReturn);

            return BadRequest("Failed to add a branch.");
        }

        [HttpGet("branches")]
        public async Task<ActionResult> GetAllBranches()
        {
            return Ok(await branchService.GetAllBranches());
        }
    }
}
