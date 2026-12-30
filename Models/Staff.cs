using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiExam8.Models
{
    public class Staff
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string? Phone { get; set; }

        public ICollection<Guest> Guests { get; set; } = new List<Guest>();


        public Department Department { get; set; }

        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }

    }
}
