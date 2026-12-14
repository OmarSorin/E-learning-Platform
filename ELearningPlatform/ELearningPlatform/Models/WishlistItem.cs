namespace ELearningPlatform.Models
{
    // Tabel asociativ student - curs pentru wishlist.
    // Cheia primara compusa (UserId, CourseId) impiedica adaugarea aceluiasi curs de doua ori.
    public class WishlistItem
    {
        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser? User { get; set; }

        public int CourseId { get; set; }
        public virtual Course? Course { get; set; }

        public DateTime AddedAt { get; set; }
    }
}
