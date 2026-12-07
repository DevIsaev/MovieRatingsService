namespace MovieRatingsService.WebHost.Requests.Rating
{
    public record class UpdateRatingRequest(Guid UserId, Guid MovieId, int Score);
}
