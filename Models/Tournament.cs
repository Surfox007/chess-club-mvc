using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChessClub.Models
{
    public class Tournament
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime EventDate { get; set; }

        [Required]
        [StringLength(200)]
        public string Venue { get; set; } = string.Empty;

        [Required]
        [Range(0, 50000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal EntryFee { get; set; }

        [Required]
        public string Status { get; set; } = "Upcoming"; // Upcoming, Ongoing, Completed
    }
}