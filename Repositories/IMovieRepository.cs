using MoviesApp.Models;

namespace MoviesApp.Repositories;

public interface IMovieRepository
{
    List<Movie> GetPaged(int pageNumber, int pageSize);
    int Count();
    Movie? GetById(int id);
    void Add(Movie movie);
    void Update(Movie movie);
    bool Delete(int id);
}
