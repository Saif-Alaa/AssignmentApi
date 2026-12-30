using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using WebApplication1.Dtos;
using WebApplication1.InterFaces;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartment departmentRepo;
        public DepartmentController(IDepartment department)
        {
            departmentRepo = department;
        }

        [HttpPost]
        public IActionResult Add(CreateDepartmentDtos createDepartmentDtos) {
            if (createDepartmentDtos.Name.IsNullOrEmpty()) { 
            return BadRequest("Enter Data");
            }
            departmentRepo.AddDepartment(createDepartmentDtos);
            return Created();
        }
    }
}
