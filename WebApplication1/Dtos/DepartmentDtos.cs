using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos
{
    public class CreateDepartmentDtos
    {
        [Required, MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
