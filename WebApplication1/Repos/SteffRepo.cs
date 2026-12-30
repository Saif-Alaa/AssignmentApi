using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos;
using WebApplication1.InterFaces;
using WebApplication1.Models;

namespace WebApplication1.Repos
{
    public class SteffRepo : ISteff
    {
        private readonly AppDbContext context;
        public SteffRepo(AppDbContext _context)
        {
            context = _context;
        }
        public void AddStaff(CreateStaffDto staff)
        {
            Staff staff1 = new Staff
            {
                Name = staff.Name,
                Email = staff.Email,
                Phone = staff.Phone,
                DepartmentId = staff.DepartmentId
            };
            context.staffs.Add(staff1);
            context.SaveChanges();
        }

        public GetStaffDto GetStaff(int id)
        {
            var r = context.staffs.Include(d => d.Department).FirstOrDefault(s => s.Id == id);
            GetStaffDto getStaffDto = new GetStaffDto { 
            Name = r.Name,
            DepartmentId = r.DepartmentId,
            Departmentname = r.Department.Name,
            Email = r.Email,
            Id = r.Id,
            Phone = r.Phone
            };
            return getStaffDto;
        }
    }
}
