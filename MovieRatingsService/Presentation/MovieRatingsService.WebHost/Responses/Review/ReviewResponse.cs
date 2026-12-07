namespace MovieRatingsService.WebHost.Responses.Review
{
    public record class ReviewResponse(
            Guid Id, Guid UserId, Guid MovieId, string Content, string Status,
            DateTime CreatedAt, DateTime? UpdatedAt);
}
