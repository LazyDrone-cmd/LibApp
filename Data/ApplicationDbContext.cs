using LibApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibApp.Data;

public class ApplicationDbContext : DbContext
{
    // Change YOUR_PASSWORD to the password you set for your local MySQL root user.
    private const string ConnectionString =
        "Server=localhost;Port=3306;Database=libapp_db;User=root;Password=NewPassword123!;";

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Book> Books => Set<Book>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseMySql(
                ConnectionString,
                ServerVersion.AutoDetect(ConnectionString));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Author>(entity =>
        {
            entity.Property(a => a.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(a => a.LastName).HasMaxLength(100).IsRequired();

            entity.HasMany(a => a.Books)
                .WithOne(b => b.Author)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.Property(g => g.Name).HasMaxLength(100).IsRequired();

            entity.HasMany(g => g.Books)
                .WithOne(b => b.Genre)
                .HasForeignKey(b => b.GenreId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.Title).HasMaxLength(250).IsRequired();
            entity.Property(b => b.ISBN).HasMaxLength(20).IsRequired();
            entity.HasIndex(b => b.ISBN).IsUnique();
        });

        // IMPORTANT: Leave this seed block commented for the FIRST migration.
        // 1) Run Add-Migration CreateBaseTables and Update-Database.
        // 2) Uncomment the SeedData block below.
        // 3) Run Add-Migration SeedData and Update-Database.
        
        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, FirstName = "George", LastName = "Orwell", BirthYear = 1903 },
            new Author { Id = 2, FirstName = "J.K.", LastName = "Rowling", BirthYear = 1965 },
            new Author { Id = 3, FirstName = "Stephen", LastName = "King", BirthYear = 1947 }
        );

        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Fantasy" },
            new Genre { Id = 2, Name = "Science Fiction" },
            new Genre { Id = 3, Name = "Horror" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Animal Farm", PublishYear = 1945, Pages = 112, IsAvailable = true, ISBN = "9780451526342", AuthorId = 1, GenreId = 2 },
            new Book { Id = 2, Title = "1984", PublishYear = 1949, Pages = 328, IsAvailable = true, ISBN = "9780451524935", AuthorId = 1, GenreId = 2 },
            new Book { Id = 3, Title = "Harry Potter", PublishYear = 1997, Pages = 223, IsAvailable = true, ISBN = "9780747532699", AuthorId = 2, GenreId = 1 },
            new Book { Id = 4, Title = "The Chamber of Secrets", PublishYear = 1998, Pages = 251, IsAvailable = true, ISBN = "9780747538493", AuthorId = 2, GenreId = 1 },
            new Book { Id = 5, Title = "The Shining", PublishYear = 1977, Pages = 447, IsAvailable = true, ISBN = "9780307743657", AuthorId = 3, GenreId = 3 },
            new Book { Id = 6, Title = "It", PublishYear = 1986, Pages = 1138, IsAvailable = true, ISBN = "9781501142970", AuthorId = 3, GenreId = 3 }
        );
        
    }
}
