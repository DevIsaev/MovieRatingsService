namespace MovieRatingsService.WebHost.Requests.Moderation
{
    //кто выполняет действие модерации
    public record class ModeratorActionRequest(Guid AdminId);
}
