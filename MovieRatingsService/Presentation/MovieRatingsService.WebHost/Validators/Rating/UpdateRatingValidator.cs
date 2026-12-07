using Domain.ValueObject.Validators;
using FluentValidation;
using MovieRatingsService.WebHost.Requests.Rating;

namespace MovieRatingsService.WebHost.Validators.Rating
{
    public class UpdateRatingValidator : AbstractValidator<UpdateRatingRequest>
    {
        public UpdateRatingValidator()
        {
            RuleFor(rating => rating.UserId).NotEmpty();
            RuleFor(rating => rating.MovieId).NotEmpty();
            RuleFor(rating => rating.Score)
                .InclusiveBetween(ScoreValidator.Min, ScoreValidator.Max);
        }
    }
}
