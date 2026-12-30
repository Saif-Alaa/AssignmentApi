using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Staff
    {
        public int Id { get; set; }
        [Required , MaxLength(100)]
        public string Name { get; set; }
        [Required , EmailAddress]
        public string Email { get; set; }
        public string? Phone { get; set; }

        public List<GuestStaff> GuestStaffs { get; set; } = new List<GuestStaff>();
        public int DepartmentId { get; set; }
        public Department Department { get; set; }

    }
}
