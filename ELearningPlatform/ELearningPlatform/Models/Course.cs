using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ELearningPlatform.Models
{
    public class Course
    {
        // Starile unui curs
        public const string StatusPending = "În așteptare";
        public const string StatusApproved = "Aprobat";
        public const string StatusRejected = "Respins";

        // Nivelurile unui curs
        public const string LevelBeginner = "Începător";
        public const string LevelIntermediate = "Mediu";
        public const string LevelAdvanced = "Avansat";

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Titlul este obligatoriu")]
        [StringLength(100, ErrorMessage = "Titlul nu poate avea mai mult de 100 de caractere")]
        [MinLength(5, ErrorMessage = "Titlul trebuie să aibă cel puțin 5 caractere")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrierea este obligatorie")]
        public string Description { get; set; } = string.Empty;

        // calea imaginii de prezentare, se seteaza in Controller dupa upload
        public string? ImageUrl { get; set; }

        // tip nullable ca sa apara mesajul din [Required]
        [Required(ErrorMessage = "Numărul de locuri este obligatoriu")]
        [Range(1, int.MaxValue, ErrorMessage = "Numărul de locuri trebuie să fie mai mare decât 0")]
        public int? AvailableSeats { get; set; }

        [Required(ErrorMessage = "Nivelul este obligatoriu")]
        public string Level { get; set; } = string.Empty;

        // se seteaza in Controller, nu din formular
        public string Status { get; set; } = StatusPending;

        // mesajul administratorului, afisat pe pagina cursului
        [StringLength(500, ErrorMessage = "Feedback-ul nu poate avea mai mult de 500 de caractere")]
        public string? AdminFeedback { get; set; }

        [Required(ErrorMessage = "Categoria este obligatorie")]
        public int? CategoryId { get; set; }
        public virtual Category? Category { get; set; }

        // FK catre instructor: se seteaza in Controller, niciodata din formular
        public string? InstructorId { get; set; }
        public virtual ApplicationUser? Instructor { get; set; }

        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<FaqItem> FaqItems { get; set; } = new List<FaqItem>();

        // pentru dropdown-urile din formular
        [NotMapped]
        public IEnumerable<SelectListItem> Categ { get; set; } = Enumerable.Empty<SelectListItem>();

        [NotMapped]
        public IEnumerable<SelectListItem> Levels { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}
