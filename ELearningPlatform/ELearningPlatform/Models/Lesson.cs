using System.ComponentModel.DataAnnotations;

namespace ELearningPlatform.Models
{
    public class Lesson
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Titlul lecției este obligatoriu")]
        [StringLength(100, ErrorMessage = "Titlul nu poate avea mai mult de 100 de caractere")]
        public string Title { get; set; } = string.Empty;

        // lectiile se afiseaza in ordinea crescatoare a acestui numar
        [Required(ErrorMessage = "Numărul de ordine este obligatoriu")]
        [Range(1, int.MaxValue, ErrorMessage = "Numărul de ordine trebuie să fie mai mare decât 0")]
        public int? OrderNumber { get; set; }

        [Required(ErrorMessage = "Conținutul lecției este obligatoriu")]
        public string TextContent { get; set; } = string.Empty;

        // calea imaginii incarcate, se seteaza in Controller dupa upload
        public string? ImageUrl { get; set; }

        // calea videoclipului incarcat sau link embed (ex. YouTube)
        [StringLength(500, ErrorMessage = "Link-ul nu poate avea mai mult de 500 de caractere")]
        public string? VideoUrl { get; set; }

        public int CourseId { get; set; }
        public virtual Course? Course { get; set; }
    }
}
