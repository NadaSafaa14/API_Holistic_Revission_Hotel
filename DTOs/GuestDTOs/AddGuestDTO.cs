using System.ComponentModel.DataAnnotations;

namespace ApiExam8.Models
{
    public class AddGuestDTo
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public ICollection<int>? StaffIds { get; set; } = new List<int>();
        public AddRoomDTO? Room { get; set; }
    }
}
