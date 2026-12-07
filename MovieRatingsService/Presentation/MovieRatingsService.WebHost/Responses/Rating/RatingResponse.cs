namespace MovieRatingsService.WebHost.Responses.Rating
{
    public record class RatingResponse(
           Guid Id, Guid UserId, Guid MovieId, int Score,
           DateTime CreatedAt, DateTime? UpdatedAt);
}
