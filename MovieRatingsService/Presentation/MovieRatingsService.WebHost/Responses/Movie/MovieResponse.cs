namespace MovieRatingsService.WebHost.Responses.Movie
{
    public record class MovieResponse(
        Guid Id,
        string Title,
        string? Description,
        int? ReleaseYear,
        string? Genre,
        string? PosterUrl,
        DateTime CreatedAt,
        Guid CreatedByAdminId,
        bool IsDeleted,
        double AverageScore,
        int RatingsCount);
}
