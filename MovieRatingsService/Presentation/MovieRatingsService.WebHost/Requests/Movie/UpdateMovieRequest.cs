namespace MovieRatingsService.WebHost.Requests.Movie
{
    //id фильма из адреса запроса (PUT api/v1/Movies/{id})
    public record class UpdateMovieRequest(
        Guid AdminId,
        string Title,
        string? Description,
        int? ReleaseYear,
        string? Genre,
        string? PosterUrl) : IMovieDetailsRequest;
}
