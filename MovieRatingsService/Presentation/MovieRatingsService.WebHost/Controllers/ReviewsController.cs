using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MovieRatingsService.Application.Models.Review;
using MovieRatingsService.Application.Service.Abstractions;
using MovieRatingsService.WebHost.Requests.Review;
using MovieRatingsService.WebHost.Responses.Review;

namespace MovieRatingsService.WebHost.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ReviewsController(IReviewsApplicationService reviewsService, IMapper mapper) : ControllerBase
    {
        [HttpGet("by-movie/{movieId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ReviewResponse>))]
        public async Task<IActionResult> GetReviewsByMovie(Guid movieId, CancellationToken cancellationToken)
        {
            var reviews = await reviewsService.GetReviewsByMovieAsync(movieId, cancellationToken);
            return Ok(mapper.Map<IEnumerable<ReviewResponse>>(reviews));
        }

        [HttpGet("by-user/{userId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ReviewResponse>))]
        public async Task<IActionResult> GetReviewsByUser(Guid userId, CancellationToken cancellationToken)
        {
            var reviews = await reviewsService.GetReviewsByUserAsync(userId, cancellationToken);
            return Ok(mapper.Map<IEnumerable<ReviewResponse>>(reviews));
        }

        [HttpGet("user/{userId:guid}/movie/{movieId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReviewResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<IActionResult> GetUserReview(Guid userId, Guid movieId, CancellationToken cancellationToken)
        {
            var review = await reviewsService.GetUserReviewAsync(userId, movieId, cancellationToken);
            if (review is null)
                return NotFound($"Рецензия пользователя {userId} на фильм {movieId} не найдена");
            return Ok(mapper.Map<ReviewResponse>(review));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ReviewResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddReview(CreateReviewRequest request, CancellationToken cancellationToken)
        {
            var model = mapper.Map<CreateReviewModel>(request);
            var created = await reviewsService.AddReviewAsync(model, cancellationToken);
            if (created is null)
                return BadRequest("Рецензия не может быть создана");

            var response = mapper.Map<ReviewResponse>(created);
            return CreatedAtAction(
                nameof(GetUserReview), new { userId = response.UserId, movieId = response.MovieId }, response);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<IActionResult> UpdateReview(UpdateReviewRequest request, CancellationToken cancellationToken)
        {
            var model = mapper.Map<UpdateReviewModel>(request);
            var updated = await reviewsService.UpdateReviewAsync(model, cancellationToken);
            if (!updated)
                return NotFound("Рецензия не найдена");
            return NoContent();
        }
    }
}