using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MovieRatingsService.Application.Models.Rating;
using MovieRatingsService.Application.Service.Abstractions;
using MovieRatingsService.WebHost.Requests.Rating;
using MovieRatingsService.WebHost.Responses.Rating;

namespace MovieRatingsService.WebHost.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class RatingsController(IRatingsApplicationService ratingsService, IMapper mapper) : ControllerBase
    {
        [HttpGet("by-movie/{movieId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<RatingResponse>))]
        public async Task<IActionResult> GetRatingsByMovie(Guid movieId, CancellationToken cancellationToken)
        {
            var ratings = await ratingsService.GetRatingsByMovieAsync(movieId, cancellationToken);
            return Ok(mapper.Map<IEnumerable<RatingResponse>>(ratings));
        }

        [HttpGet("by-user/{userId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<RatingResponse>))]
        public async Task<IActionResult> GetRatingsByUser(Guid userId, CancellationToken cancellationToken)
        {
            var ratings = await ratingsService.GetRatingsByUserAsync(userId, cancellationToken);
            return Ok(mapper.Map<IEnumerable<RatingResponse>>(ratings));
        }

        [HttpGet("user/{userId:guid}/movie/{movieId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RatingResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<IActionResult> GetUserRating(Guid userId, Guid movieId, CancellationToken cancellationToken)
        {
            var rating = await ratingsService.GetUserRatingAsync(userId, movieId, cancellationToken);
            if (rating is null)
                return NotFound($"Оценка пользователя {userId} на фильм {movieId} не найдена");
            return Ok(mapper.Map<RatingResponse>(rating));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(RatingResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RateMovie(CreateRatingRequest request, CancellationToken cancellationToken)
        {
            var model = mapper.Map<CreateRatingModel>(request);
            var created = await ratingsService.RateMovieAsync(model, cancellationToken);
            if (created is null)
                return BadRequest("Оценка не может быть создана");

            var response = mapper.Map<RatingResponse>(created);
            return CreatedAtAction(
                nameof(GetUserRating), new { userId = response.UserId, movieId = response.MovieId }, response);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<IActionResult> UpdateRating(UpdateRatingRequest request, CancellationToken cancellationToken)
        {
            var model = mapper.Map<UpdateRatingModel>(request);
            var updated = await ratingsService.UpdateRatingAsync(model, cancellationToken);
            if (!updated)
                return NotFound("Оценка не найдена");
            return NoContent();
        }
    }
}