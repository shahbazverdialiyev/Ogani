using FluentValidation;
using Ogani.WebApp.DTOs.Client.OrderDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Business.Validators.OrderValidators
{
    public class CheckoutValidator : AbstractValidator<CheckoutDTO>
    {
        public CheckoutValidator()
        {
            RuleFor(c => c.FirstName)
                .NotEmpty().WithMessage("First Name is required.")
                .MaximumLength(50).WithMessage("First Name cannot exceed 50 characters.");

            RuleFor(c => c.LastName)
                .NotEmpty().WithMessage("Last Name is required.")
                .MaximumLength(50).WithMessage("Last Name cannot exceed 50 characters.");

            RuleFor(c => c.Phone)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Phone is required.")
                .Matches(@"^\+?[0-9\s\-()]{7,20}$").WithMessage("Enter a valid phone number.")
                .MaximumLength(20).WithMessage("Phone cannot exceed 20 characters.");

            RuleFor(c => c.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Enter a valid email address.")
                .MaximumLength(256).WithMessage("Email cannot exceed 256 characters.");

            RuleFor(c => c.Country)
                .NotEmpty().WithMessage("Country is required.")
                .MaximumLength(100).WithMessage("Country cannot exceed 100 characters.");

            RuleFor(c => c.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(300).WithMessage("Address cannot exceed 300 characters.");

            RuleFor(c => c.ZipCode)
                .NotEmpty().WithMessage("Zip Code is required.")
                .MaximumLength(20).WithMessage("Zip Code cannot exceed 20 characters.");

            RuleFor(c => c.Note)
                .MaximumLength(500).WithMessage("Note cannot exceed 500 characters.");
        }
    }
}
