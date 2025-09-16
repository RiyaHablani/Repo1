using Microsoft.EntityFrameworkCore;
using WordWell.Models;

namespace WordWell.Data
{
    public class WordWellDbContext : DbContext
    {
        public WordWellDbContext(DbContextOptions<WordWellDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User entity configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
                
                // Unique constraints
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Book entity configuration
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Author).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Genre).HasMaxLength(50);
                entity.Property(e => e.Publisher).HasMaxLength(100);
                entity.Property(e => e.PublicationYear).IsRequired();
                
                // Foreign key relationship - Book belongs to User (Author)
                entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey("AuthorId")
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed data
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", Email = "admin@wordwell.com", Password = "admin123", Role = "Admin" },
                new User { Id = 2, Username = "user1", Email = "user1@wordwell.com", Password = "user123", Role = "User" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = "1", Title = "Sample Book 1", Author = "Author 1", Description = "Description 1", Genre = "Fiction", Publisher = "Publisher 1", PublicationYear = 2023 },
                new Book { Id = "2", Title = "Sample Book 2", Author = "Author 2", Description = "Description 2", Genre = "Non-Fiction", Publisher = "Publisher 2", PublicationYear = 2022 }
            );
        }
    }
}
