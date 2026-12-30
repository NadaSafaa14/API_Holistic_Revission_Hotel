using System.ComponentModel.DataAnnotations;

namespace ApiExam8.Models
{
    public class AddDepartmentDTO
    {
        [Required, MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
