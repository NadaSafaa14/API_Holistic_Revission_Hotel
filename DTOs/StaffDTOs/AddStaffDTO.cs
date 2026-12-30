using System.ComponentModel.DataAnnotations;

namespace ApiExam8.Models
{
    public class AddStaffDTO
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string? Phone { get; set; }
        public int DepartmentId { get; set; }

    }
}
