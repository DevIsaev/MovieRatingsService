namespace MovieRatingsService.WebHost.Requests.Rating
{
    public record class CreateRatingRequest(Guid UserId, Guid MovieId, int Score);
}
