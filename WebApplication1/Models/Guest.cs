using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Guest
    {
        public int Id { get; set; }
        [Required , MaxLength(100)]
        public string Name { get; set; }
        [Required , EmailAddress]
        public string Email { get; set; }
        public List<GuestStaff> GuestStaffs { get; set; } = new List<GuestStaff>();

        public Room room { get; set; }

    }
}
