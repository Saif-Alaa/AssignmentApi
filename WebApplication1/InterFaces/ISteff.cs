using WebApplication1.Dtos;
using WebApplication1.Models;

namespace WebApplication1.InterFaces
{
    public interface ISteff
    {
        void AddStaff(CreateStaffDto staff);
        GetStaffDto GetStaff(int id);
    }
}
