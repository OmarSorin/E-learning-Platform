namespace ELearningPlatform.Models
{
    public class WishlistItem
    {
        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser? User { get; set; }

        public int CourseId { get; set; }
        public virtual Course? Course { get; set; }

        public DateTime AddedAt { get; set; }
    }
}
