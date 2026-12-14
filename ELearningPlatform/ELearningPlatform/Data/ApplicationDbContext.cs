using ELearningPlatform.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ELearningPlatform.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<InstructorRequest> InstructorRequests { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<FaqItem> FaqItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // primul! configureaza tabelele Identity
            base.OnModelCreating(modelBuilder);

            // Curs - Instructor: un instructor are mai multe cursuri
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Instructor)
                .WithMany(u => u.Courses)
                .HasForeignKey(c => c.InstructorId);

            // Inscriere: cheie primara compusa, un student o singura data la un curs
            modelBuilder.Entity<Enrollment>()
                .HasKey(e => new { e.UserId, e.CourseId });

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.User)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.UserId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);

            // Wishlist: cheie primara compusa, un curs o singura data in wishlist
            modelBuilder.Entity<WishlistItem>()
                .HasKey(w => new { w.UserId, w.CourseId });

            modelBuilder.Entity<WishlistItem>()
                .HasOne(w => w.User)
                .WithMany(u => u.WishlistItems)
                .HasForeignKey(w => w.UserId);

            modelBuilder.Entity<WishlistItem>()
                .HasOne(w => w.Course)
                .WithMany(c => c.WishlistItems)
                .HasForeignKey(w => w.CourseId);
        }
    }
}
