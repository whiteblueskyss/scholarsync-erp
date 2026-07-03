using FluentValidation;
using ScholarSync.Application.DTOs.Gallery;

namespace ScholarSync.Application.Validators.Gallery;

public class CreateGalleryCategoryDtoValidator : AbstractValidator<CreateGalleryCategoryDto>
{
    public CreateGalleryCategoryDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Category name is required.")
            .MaximumLength(100).WithMessage("Category name must not exceed 100 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.CoverImageUrl)
            .MaximumLength(500).WithMessage("Cover image URL must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.CoverImageUrl));

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0).WithMessage("Display order must be zero or greater.");
    }
}
