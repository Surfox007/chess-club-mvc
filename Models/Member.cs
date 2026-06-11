using System.ComponentModel.DataAnnotations;

namespace ChessClub.Models
{
    public class Member
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 3000)]
        public int Rating { get; set; }

        public string Title { get; set; } = "Unrated"; // e.g., CM, FM, IM, GM

        public DateTime JoinDate { get; set; } = DateTime.Now;
    }
}