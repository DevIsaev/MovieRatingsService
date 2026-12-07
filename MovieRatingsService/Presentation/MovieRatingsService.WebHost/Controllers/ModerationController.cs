using Microsoft.AspNetCore.Mvc;
using MovieRatingsService.Application.Service.Abstractions;
using MovieRatingsService.WebHost.Requests.Moderation;

namespace MovieRatingsService.WebHost.Controllers
{
    // Действия администратора над чужими рецензиями и оценками (нужно право moderate_reviews)
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ModerationController(IModerationApplicationService moderationService) : ControllerBase
    {
        [HttpPost("reviews/{reviewId:guid}/hide")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> HideReview(
            Guid reviewId, ModeratorActionRequest request, CancellationToken cancellationToken)
        {
            var done = await moderationService.HideReviewAsync(request.AdminId, reviewId, cancellationToken);
            if (!done)
                return NotFound($"Рецензия с id:{reviewId} не найдена");
            return NoContent();
        }

        [HttpPost("reviews/{reviewId:guid}/unhide")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UnhideReview(
            Guid reviewId, ModeratorActionRequest request, CancellationToken cancellationToken)
        {
            var done = await moderationService.UnhideReviewAsync(request.AdminId, reviewId, cancellationToken);
            if (!done)
                return NotFound($"Рецензия с id:{reviewId} не найдена");
            return NoContent();
        }

        [HttpDelete("ratings/{ratingId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeleteRating(
            Guid ratingId, [FromQuery] Guid adminId, CancellationToken cancellationToken)
        {
            if (adminId == Guid.Empty)
                return BadRequest("Не указан adminId");

            var done = await moderationService.DeleteRatingAsync(adminId, ratingId, cancellationToken);
            if (!done)
                return NotFound($"Оценка с id:{ratingId} не найдена");
            return NoContent();
        }
    }
}