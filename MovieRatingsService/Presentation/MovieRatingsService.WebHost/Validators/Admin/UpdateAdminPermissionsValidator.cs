using FluentValidation;
using MovieRatingsService.WebHost.Requests.Admin;

namespace MovieRatingsService.WebHost.Validators.Admin
{
    public class UpdateAdminPermissionsValidator : AbstractValidator<UpdateAdminPermissionsRequest>
    {
        public UpdateAdminPermissionsValidator()
        {
            RuleFor(request => request.Permissions)
                .NotEmpty();
        }
    }
}
