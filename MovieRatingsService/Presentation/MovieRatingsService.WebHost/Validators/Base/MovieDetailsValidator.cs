using Domain.ValueObject.Validators;
using FluentValidation;
using MovieRatingsService.WebHost.Requests.Movie;

namespace MovieRatingsService.WebHost.Validators.Base
{
    // Общие правила для создания и изменения фильма
    public abstract class MovieDetailsValidator<T> : AbstractValidator<T> where T : IMovieDetailsRequest
    {
        protected MovieDetailsValidator()
        {
            RuleFor(movie => movie.AdminId)
                .NotEmpty();

            RuleFor(movie => movie.Title)
                .NotEmpty()
                .MaximumLength(TitleValidator.MaxLength);

            RuleFor(movie => movie.Description)
                .MaximumLength(DescriptionValidator.MaxLength);

            // Верхняя граница года считается при каждой проверке, а не один раз при создании валидатора
            RuleFor(movie => movie.ReleaseYear)
                .Must(year => year >= ReleaseYearValidator.MinYear && year <= DateTime.UtcNow.Year + 5)
                .When(movie => movie.ReleaseYear.HasValue)
                .WithMessage($"Год выхода должен быть не раньше {ReleaseYearValidator.MinYear} и не позже текущего года + 5.");

            RuleFor(movie => movie.Genre)
                .NotEmpty()
                .MaximumLength(GenreValidator.MaxLength)
                .When(movie => movie.Genre is not null);

            RuleFor(movie => movie.PosterUrl)
                .NotEmpty()
                .MaximumLength(PosterUrlValidator.MaxLength)
                .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
                .When(movie => movie.PosterUrl is not null)
                .WithMessage("Ссылка на постер должна быть абсолютным адресом.");
        }
    }
}