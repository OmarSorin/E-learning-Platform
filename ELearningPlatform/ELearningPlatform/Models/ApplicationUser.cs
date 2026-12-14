using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ELearningPlatform.Models
{
    public class ApplicationUser : IdentityUser
    {
        [StringLength(100)]
        public string? FullName { get; set; }

        public virtual ICollection<InstructorRequest> InstructorRequests { get; set; } = new List<InstructorRequest>();
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
