using Microsoft.AspNetCore.Mvc;
using MoviesApp.Dtos;
using MoviesApp.Models;
using MoviesApp.Repositories;

namespace MoviesApp.Controllers;

[ApiController]
[Route("api/movies")]
public class MoviesController : ControllerBase
{
    private readonly IMovieRepository _repository;

    public MoviesController(IMovieRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public ActionResult<PagedResultDto<MovieReadDto>> GetMovies([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 5)
    {
        if (pageNumber <= 0 || pageSize <= 0)
        {
            return BadRequest("pageNumber and pageSize must be greater than 0.");
        }

        var totalRecords = _repository.Count();
        var totalPages = totalRecords == 0 ? 0 : (int)Math.Ceiling(totalRecords / (double)pageSize);
        var movies = _repository.GetPaged(pageNumber, pageSize)
            .Select(MapToReadDto)
            .ToList();

        var response = new PagedResultDto<MovieReadDto>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages,
            Data = movies
        };

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public ActionResult<MovieReadDto> GetMovie(int id)
    {
        var movie = _repository.GetById(id);
        if (movie is null)
        {
            return NotFound();
        }

        return Ok(MapToReadDto(movie));
    }

    [HttpPost]
    public ActionResult<MovieReadDto> CreateMovie(MovieCreateDto movieDto)
    {
        var movie = new Movie
        {
            Title = movieDto.Title,
            ReleaseYear = movieDto.ReleaseYear,
            Genre = movieDto.Genre,
            ImgUrl = movieDto.ImgUrl
        };

        _repository.Add(movie);

        var readDto = MapToReadDto(movie);
        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, readDto);
    }

    [HttpPut("{id:int}")]
    public ActionResult<MovieReadDto> UpdateMovie(int id, MovieUpdateDto movieDto)
    {
        var movie = _repository.GetById(id);
        if (movie is null)
        {
            return NotFound();
        }

        movie.Title = movieDto.Title;
        movie.ReleaseYear = movieDto.ReleaseYear;
        movie.Genre = movieDto.Genre;
        movie.ImgUrl = movieDto.ImgUrl;

        _repository.Update(movie);

        return Ok(MapToReadDto(movie));
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteMovie(int id)
    {
        var wasDeleted = _repository.Delete(id);
        if (!wasDeleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    private static MovieReadDto MapToReadDto(Movie movie)
    {
        return new MovieReadDto
        {
            Id = movie.Id,
            Title = movie.Title,
            ReleaseYear = movie.ReleaseYear,
            Genre = movie.Genre,
            ImgUrl = movie.ImgUrl
        };
    }
}
