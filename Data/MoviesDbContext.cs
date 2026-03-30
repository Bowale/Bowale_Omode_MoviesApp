using Microsoft.EntityFrameworkCore;
using MoviesApp.Models;

namespace MoviesApp.Data
{
    public class MoviesDbContext : DbContext
    {
        public MoviesDbContext(DbContextOptions<MoviesDbContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies => Set<Movie>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 101, Title = "Avatar", ReleaseYear = 2025, Genre = "Action", ImgUrl = "avatar.jpg" },
                new Movie { Id = 102, Title = "Man In Black", ReleaseYear = 2016, Genre = "SciFi", ImgUrl = "mib.jpg" },
                new Movie { Id = 103, Title = "Home Alone", ReleaseYear = 1998, Genre = "Comedy", ImgUrl = "hl.jpg" },
                new Movie { Id = 104, Title = "Up", ReleaseYear = 2018, Genre = "Drama", ImgUrl = "up.jpg" }
            );
        }
    }
}
