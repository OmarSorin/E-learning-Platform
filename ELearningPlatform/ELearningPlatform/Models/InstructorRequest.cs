using System.ComponentModel.DataAnnotations;

namespace ELearningPlatform.Models
{
    public class InstructorRequest
    {
        public const string StatusPending = "În așteptare";
        public const string StatusApproved = "Aprobată";
        public const string StatusRejected = "Respinsă";

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Motivația este obligatorie")]
        [StringLength(500, ErrorMessage = "Motivația nu poate avea mai mult de 500 de caractere")]
        [MinLength(20, ErrorMessage = "Motivația trebuie să aibă cel puțin 20 de caractere")]
        public string Motivation { get; set; } = string.Empty;

        // Status si UserId se seteaza in controller
        public string Status { get; set; } = StatusPending;

        public DateTime CreatedAt { get; set; }

        public string? UserId { get; set; }
        public virtual ApplicationUser? User { get; set; }
    }
}
