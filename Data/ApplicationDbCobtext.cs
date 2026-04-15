using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using TheNewsToday.Models;

namespace TheNewsToday.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<NewsItem> NewsItems { get; set; } = null!;
        public DbSet<UserReport> UserReports { get; set; }

        // Добавяме DbSet за новия модел коментари
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Валидатор за LikedByUsers (остава, защото той все още е List<string>)
            var stringListComparer = new ValueComparer<List<string>>(
                (c1, c2) => (c1 ?? new List<string>()).SequenceEqual(c2 ?? new List<string>()),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => (c ?? new List<string>()).ToList());

            // Конфигурация само за LikedByUsers
            modelBuilder.Entity<NewsItem>()
                .Property(e => e.LikedByUsers)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                )
                .Metadata.SetValueComparer(stringListComparer);

            // --- КОНФИГУРАЦИЯ ЗА THREADED COMMENTS ---
            // Тук описваме връзката "един към много" за отговорите (Replies)
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.ParentComment)
                .WithMany(c => c.Replies)
                .HasForeignKey(c => c.ParentCommentId)
                .OnDelete(DeleteBehavior.Restrict); // Важно, за да не се трие всичко каскадно
        }
    }
}

