using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiExam8.Models
{
    public class Guest
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }


        public ICollection<Staff> Staffs { get; set; } = new List<Staff>();

        public Room? Room { get; set; }

        [ForeignKey(nameof(Room))]
        public int? RoomId { get; set; }

    }
}
