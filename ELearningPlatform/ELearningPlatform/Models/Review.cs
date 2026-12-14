using System.ComponentModel.DataAnnotations;

namespace ELearningPlatform.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        [StringLength(1000, ErrorMessage = "Review-ul nu poate avea mai mult de 1000 de caractere")]
        public string? Comment { get; set; }

        [Range(1, 5, ErrorMessage = "Rating-ul trebuie să fie între 1 și 5")]
        public int? Rating { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? UserId { get; set; }
        public virtual ApplicationUser? User { get; set; }

        public int CourseId { get; set; }
        public virtual Course? Course { get; set; }
    }
}
