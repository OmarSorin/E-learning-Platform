using System.ComponentModel.DataAnnotations;

namespace ELearningPlatform.Models
{
    // Intrebare frecventa a unui curs, folosita si de asistentul AI
    public class FaqItem
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Întrebarea este obligatorie")]
        [StringLength(300, ErrorMessage = "Întrebarea nu poate avea mai mult de 300 de caractere")]
        public string Question { get; set; } = string.Empty;

        [Required(ErrorMessage = "Răspunsul este obligatoriu")]
        public string Answer { get; set; } = string.Empty;

        public int CourseId { get; set; }
        public virtual Course? Course { get; set; }
    }
}
