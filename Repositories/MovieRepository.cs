using MoviesApp.Data;
using MoviesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace MoviesApp.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly MoviesDbContext _context;

        public MovieRepository(MoviesDbContext context)
        {
            _context = context;
        }

        public List<Movie> GetPaged(int pageNumber, int pageSize)
        {
            return _context.Movies
                .AsNoTracking()
                .OrderBy(m => m.Title)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public int Count()
        {
            return _context.Movies.Count();
        }

        public Movie? GetById(int id)
        {
            return _context.Movies.Find(id);
        }

        public void Add(Movie movie)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
        }

        public void Update(Movie movie)
        {
            _context.Movies.Update(movie);
            _context.SaveChanges();
        }

        public bool Delete(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie is null)
            {
                return false;
            }

            _context.Movies.Remove(movie);
            _context.SaveChanges();
            return true;
        }
    }
}
