using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Model.DTOs.ProductDtos
{
    public class AddProductDtoValidator : AbstractValidator<AddProductDto>
    {
        public AddProductDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage(x => $"{nameof(x.Name)} cannot be empty");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage(x => $"{nameof(x.Description)} cannot be empty");
        }
    }



    public class UpdateProductDtoValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductDtoValidator()
        {
            RuleFor(x => x.Name)
                .Must(value => value == null || !string.IsNullOrWhiteSpace(value))
                .WithMessage(x => $"{nameof(x.Name)} cannot be empty if provided.");

            RuleFor(x => x.Description)
                .Must(value => value == null || !string.IsNullOrWhiteSpace(value))
                .WithMessage(x => $"{nameof(x.Description)} cannot be empty if provided.");
        }
    }
}
