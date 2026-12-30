using WebApplication1.Data;
using WebApplication1.Dtos;
using WebApplication1.InterFaces;
using WebApplication1.Models;

namespace WebApplication1.Repos
{
    public class DepartmentRepos : IDepartment
    {
        private readonly AppDbContext context;
        public DepartmentRepos(AppDbContext _context)
        {
            context = _context;
        }
        public void AddDepartment(CreateDepartmentDtos createDepartmentDtos)
        {
            Department department = new Department { 
            Name = createDepartmentDtos.Name,
            Description = createDepartmentDtos.Description
            };

            context.departments.Add(department);
            context.SaveChanges();
        }
    }
}
