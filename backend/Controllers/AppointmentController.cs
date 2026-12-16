using backend.Dto;
using backend.Entities;
using backend.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    public class AppointmentController(IBranchService branchService, IServicesService serviceService) : BaseApiController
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

        // Services endpoints will go here
        [HttpPost("service")]
        public async Task<ActionResult> AddService(ServiceDto serviceDto)
        {
            var service = new Service
            {
                ServiceName = serviceDto.ServiceName,
                Description = serviceDto.Description,
                IsActive = serviceDto.IsActive
            };

            var serviceToReturn = await serviceService.AddService(service);

            if (serviceToReturn != null) return Ok(serviceToReturn);

            return BadRequest("Failed to add a service.");
        }

        [HttpGet("services")]
        public async Task<ActionResult> GetAllServices()
        {
            return Ok(await serviceService.GetAllServices());
        }
    }
}
