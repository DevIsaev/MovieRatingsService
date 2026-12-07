using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MovieRatingsService.Application.Models.Movie;
using MovieRatingsService.Application.Service.Abstractions;
using MovieRatingsService.WebHost.Requests.Movie;
using MovieRatingsService.WebHost.Responses.Movie;

namespace MovieRatingsService.WebHost.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class MoviesController(IMoviesApplicationService moviesService, IMapper mapper) : ControllerBase
    {
        //без параметра возвращает все фильмы, с параметром title ищет по части названия
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<MovieResponse>))]
        public async Task<IActionResult> GetMovies([FromQuery] string? title, CancellationToken cancellationToken)
        {
            var movies = string.IsNullOrWhiteSpace(title)
                ? await moviesService.GetMoviesAsync(cancellationToken)
                : await moviesService.SearchMoviesAsync(title, cancellationToken);
            return Ok(mapper.Map<IEnumerable<MovieResponse>>(movies));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(MovieResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<IActionResult> GetMovieById(Guid id, CancellationToken cancellationToken)
        {
            var movie = await moviesService.GetMovieByIdAsync(id, cancellationToken);
            if (movie is null)
                return NotFound($"Фильм с id:{id} не найден");
            return Ok(mapper.Map<MovieResponse>(movie));
        }

        [HttpGet("by-admin/{adminId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<MovieResponse>))]
        public async Task<IActionResult> GetMoviesByAdmin(Guid adminId, CancellationToken cancellationToken)
        {
            var movies = await moviesService.GetMoviesByAdminAsync(adminId, cancellationToken);
            return Ok(mapper.Map<IEnumerable<MovieResponse>>(movies));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(MovieResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateMovie(CreateMovieRequest request, CancellationToken cancellationToken)
        {
            var model = mapper.Map<CreateMovieModel>(request);
            var created = await moviesService.CreateMovieAsync(model, cancellationToken);
            if (created is null)
                return BadRequest("Фильм не может быть создан");

            var response = mapper.Map<MovieResponse>(created);
            return CreatedAtAction(nameof(GetMovieById), new { id = response.Id }, response);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateMovie(Guid id, UpdateMovieRequest request, CancellationToken cancellationToken)
        {
            //id фильма приходит из адреса, поэтому модель собираем вручную
            var model = new UpdateMovieModel(
                id, request.AdminId, request.Title, request.Description,
                request.ReleaseYear, request.Genre, request.PosterUrl);

            var updated = await moviesService.UpdateMovieAsync(model, cancellationToken);
            if (!updated)
                return NotFound($"Фильм с id:{id} не найден");
            return NoContent();
        }

        // adminId передаётся в строке запроса: у DELETE нет тела
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeleteMovie(Guid id, [FromQuery] Guid adminId, CancellationToken cancellationToken)
        {
            if (adminId == Guid.Empty)
                return BadRequest("Не указан adminId");

            var deleted = await moviesService.DeleteMovieAsync(adminId, id, cancellationToken);
            if (!deleted)
                return NotFound($"Фильм с id:{id} не найден");
            return NoContent();
        }
    }
}