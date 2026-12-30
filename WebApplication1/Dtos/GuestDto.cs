using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos
{
    public class CreateGuestDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public List<int> StaffIDs { get; set; } 
        public string RoomNumber { get; set; }
        public string Type { get; set; }


    }

    public class PutGuestDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public string RoomNumber { get; set; }
        public string Type { get; set; }


    }

    public class GettGuestDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<int> StaffIDs { get; set; }
        public string RoomNumber { get; set; }
        public string Type { get; set; }


    }
}
