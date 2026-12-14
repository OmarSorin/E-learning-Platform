namespace ELearningPlatform.Models
{
    // Tabel asociativ student - curs.
    // Cheia primara compusa (UserId, CourseId) e configurata in ApplicationDbContext
    // si impiedica inscrierea de doua ori la acelasi curs.
    public class Enrollment
    {
        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser? User { get; set; }

        public int CourseId { get; set; }
        public virtual Course? Course { get; set; }

        public DateTime EnrolledAt { get; set; }
    }
}
