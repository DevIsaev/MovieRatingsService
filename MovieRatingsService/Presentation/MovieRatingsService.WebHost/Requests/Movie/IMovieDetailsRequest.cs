namespace MovieRatingsService.WebHost.Requests.Movie
{
    //общие поля создания и изменения фильма для описания их проверку один раз
    public interface IMovieDetailsRequest
    {
        Guid AdminId { get; }
        string Title { get; }
        string? Description { get; }
        int? ReleaseYear { get; }
        string? Genre { get; }
        string? PosterUrl { get; }
    }
}
