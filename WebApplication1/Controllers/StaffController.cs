using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos;
using WebApplication1.InterFaces;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly ISteff staffRepo;
        public StaffController(ISteff _staffRepo)
        {
            staffRepo = _staffRepo;
        }

        [HttpPost]
        public IActionResult Add(CreateStaffDto createStaffDto)
        {
            if (createStaffDto == null) {
                return BadRequest("Enter Data");
            }
            staffRepo.AddStaff(createStaffDto);
            return Created();
        }

        [HttpGet]
        public IActionResult get(int id)
        {
            var r = staffRepo.GetStaff(id);
            if (r == null) {
                return NotFound();

            }

            return Ok(r);
        }
    }
}
