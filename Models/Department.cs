using System.ComponentModel.DataAnnotations;

namespace ApiExam8.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }


        public ICollection<Staff> StaffMembers { get; set; } = new List<Staff>();
    }
}
