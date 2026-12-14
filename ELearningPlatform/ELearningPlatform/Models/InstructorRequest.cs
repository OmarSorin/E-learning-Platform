using System.ComponentModel.DataAnnotations;

namespace ELearningPlatform.Models
{
    public class InstructorRequest
    {
        // Starile unei cereri
        public const string StatusPending = "În așteptare";
        public const string StatusApproved = "Aprobată";
        public const string StatusRejected = "Respinsă";

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Motivația este obligatorie")]
        [StringLength(500, ErrorMessage = "Motivația nu poate avea mai mult de 500 de caractere")]
        [MinLength(20, ErrorMessage = "Motivația trebuie să aibă cel puțin 20 de caractere")]
        public string Motivation { get; set; } = string.Empty;

        // se seteaza in Controller, nu din formular
        public string Status { get; set; } = StatusPending;

        public DateTime CreatedAt { get; set; }

        // FK catre utilizator: se seteaza in Controller din _userManager.GetUserId(User)
        public string? UserId { get; set; }
        public virtual ApplicationUser? User { get; set; }
    }
}
