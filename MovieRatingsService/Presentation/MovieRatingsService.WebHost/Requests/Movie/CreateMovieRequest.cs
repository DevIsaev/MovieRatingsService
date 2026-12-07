namespace MovieRatingsService.WebHost.Requests.Movie
{
    public record class CreateMovieRequest(
           Guid AdminId,
           string Title,
           string? Description,
           int? ReleaseYear,
           string? Genre,
           string? PosterUrl) : IMovieDetailsRequest;
}
