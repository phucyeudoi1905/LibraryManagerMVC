using LIBRARYMANAGERMVC_2213795.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LIBRARYMANAGERMVC_2213795.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Book> Books => Set<Book>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>()
                .HasMany(c => c.Books)
                .WithOne(b => b.Category)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data (3 categories, 6 books)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Fiction", Description = "Novels and stories" },
                new Category { CategoryId = 2, CategoryName = "Technology", Description = "Tech books" },
                new Category { CategoryId = 3, CategoryName = "History", Description = "Historical books" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { BookId = 1, Title = "1984", Author = "George Orwell", ISBN = "9780451524935", PublishedYear = 1949, CategoryId = 1 },
                new Book { BookId = 2, Title = "Brave New World", Author = "Aldous Huxley", ISBN = "9780060850524", PublishedYear = 1932, CategoryId = 1 },
                new Book { BookId = 3, Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", PublishedYear = 2008, CategoryId = 2 },
                new Book { BookId = 4, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", ISBN = "9780201616224", PublishedYear = 1999, CategoryId = 2 },
                new Book { BookId = 5, Title = "Sapiens", Author = "Yuval Noah Harari", ISBN = "9780062316110", PublishedYear = 2011, CategoryId = 3 },
                new Book { BookId = 6, Title = "Guns, Germs, and Steel", Author = "Jared Diamond", ISBN = "9780393354324", PublishedYear = 1997, CategoryId = 3 }
            );
        }
    }
}


