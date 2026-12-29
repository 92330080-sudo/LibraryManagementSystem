using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem
{
    // Entity Framework Core: this class connects our classes to the tables of the database
    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        // Which database to use
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(DbConfig.ConnectionString);
        }

        // Which class goes to which table, and which property goes to which column
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ---- Authors table ----
            modelBuilder.Entity<Author>().ToTable("Authors");
            modelBuilder.Entity<Author>().HasKey(a => a.ID);
            modelBuilder.Entity<Author>().Property(a => a.ID).HasColumnName("AuthorID");
            modelBuilder.Entity<Author>().Property(a => a.Name).HasColumnName("AuthorName");

            // ---- Categories table ----
            modelBuilder.Entity<Category>().ToTable("Categories");
            modelBuilder.Entity<Category>().HasKey(c => c.ID);
            modelBuilder.Entity<Category>().Property(c => c.ID).HasColumnName("CategoryID");
            modelBuilder.Entity<Category>().Property(c => c.Name).HasColumnName("CategoryName");

            // ---- Books table (with its two foreign keys) ----
            modelBuilder.Entity<Book>().ToTable("Books");
            modelBuilder.Entity<Book>().HasKey(b => b.BookID);
            modelBuilder.Entity<Book>().HasOne(b => b.Author).WithMany().HasForeignKey(b => b.AuthorID);
            modelBuilder.Entity<Book>().HasOne(b => b.Category).WithMany().HasForeignKey(b => b.CategoryID);

            // ---- ActivityLog table ----
            modelBuilder.Entity<ActivityLog>().ToTable("ActivityLog");
            modelBuilder.Entity<ActivityLog>().HasKey(l => l.LogID);
        }
    }
}