using FluentValidation;
using MovieRatingsService.WebHost.Requests.Admin;
using MovieRatingsService.WebHost.Validators.Base;

namespace MovieRatingsService.WebHost.Validators.Admin
{
    public class CreateAdminValidator : AbstractValidator<CreateAdminRequest>
    {
        public CreateAdminValidator()
        {
            RuleFor(admin => admin.Username)
                .SetValidator(new UsernamePresentationValidator());

            RuleFor(admin => admin.Permissions)
                .NotEmpty();
        }
    }
}
