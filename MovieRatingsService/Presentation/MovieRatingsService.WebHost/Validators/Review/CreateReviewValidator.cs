using Domain.ValueObject.Validators;
using FluentValidation;
using MovieRatingsService.WebHost.Requests.Review;

namespace MovieRatingsService.WebHost.Validators.Review
{
    public class CreateReviewValidator : AbstractValidator<CreateReviewRequest>
    {
        public CreateReviewValidator()
        {
            RuleFor(review => review.UserId).NotEmpty();
            RuleFor(review => review.MovieId).NotEmpty();
            RuleFor(review => review.Content)
                .NotEmpty()
                .MaximumLength(ReviewContentValidator.MaxLength);
        }
    }
}
