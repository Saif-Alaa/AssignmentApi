using System.Security.Cryptography.X509Certificates;

namespace WebApplication1.Models
{
    public class GuestStaff
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public Guest Guest { get; set; }
        public int StaffId { get; set; }
        public Staff Staff { get; set; }
    }
}
