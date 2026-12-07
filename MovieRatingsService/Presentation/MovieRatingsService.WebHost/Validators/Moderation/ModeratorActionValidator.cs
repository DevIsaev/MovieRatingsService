using FluentValidation;
using MovieRatingsService.WebHost.Requests.Moderation;

namespace MovieRatingsService.WebHost.Validators.Moderation
{
    public class ModeratorActionValidator : AbstractValidator<ModeratorActionRequest>
    {
        public ModeratorActionValidator()
        {
            RuleFor(request => request.AdminId).NotEmpty();
        }
    }
}
