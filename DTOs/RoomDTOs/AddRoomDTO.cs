using System.ComponentModel.DataAnnotations;

namespace ApiExam8.Models
{
    public class AddRoomDTO
    {
        [Required]
        public string RoomNumber { get; set; }

        [Required, MaxLength(50)]
        public string Type { get; set; }
    }
}
