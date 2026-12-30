using WebApplication1.Dtos;
using WebApplication1.Models;

namespace WebApplication1.InterFaces
{
    public interface IDepartment
    {
        void AddDepartment(CreateDepartmentDtos createDepartmentDtos);
    }
}
