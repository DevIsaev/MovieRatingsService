namespace MovieRatingsService.WebHost.Requests.Review
{
    public record class CreateReviewRequest(Guid UserId, Guid MovieId, string Content);
}
