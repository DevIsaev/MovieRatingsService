namespace MovieRatingsService.WebHost.Requests.Review
{
    public record class UpdateReviewRequest(Guid UserId, Guid MovieId, string Content);
}
