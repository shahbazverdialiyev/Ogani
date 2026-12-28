using FluentValidation;
using Ogani.WebApp.DTOs.AppUserDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Business.Validators.AppUserValidators
{
    public class UpdateUserRolesValidator : AbstractValidator<UpdateUserRolesDTO>
    {
        public UpdateUserRolesValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId cannot be empty.");

            RuleFor(x => x.Roles)
                .NotNull().WithMessage("Roles list must be provided.");

            RuleForEach(x => x.Roles)
                .NotEmpty().WithMessage("Role name cannot be empty.")
                .MaximumLength(256).WithMessage("Role name cannot exceed 256 characters.");

            RuleFor(x => x.Roles)
                .Must(roles => roles.Distinct(StringComparer.OrdinalIgnoreCase).Count() == roles.Count)
                .WithMessage("The roles list contains duplicate roles.")
                .When(x => x.Roles is not null);
        }
    }
}
