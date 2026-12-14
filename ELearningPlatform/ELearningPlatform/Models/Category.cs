using System.ComponentModel.DataAnnotations;

namespace ELearningPlatform.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele categoriei este obligatoriu")]
        [StringLength(50, ErrorMessage = "Numele categoriei nu poate avea mai mult de 50 de caractere")]
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
