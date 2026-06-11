using System.ComponentModel.DataAnnotations;

namespace ChessClub.Models
{
    public class Announcement
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime DatePosted { get; set; } = DateTime.Now;

        [Required]
        public string Category { get; set; } = "General"; // Tournament, Notice, Training, General
    }
}