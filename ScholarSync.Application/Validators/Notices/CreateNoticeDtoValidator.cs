using FluentValidation;
using ScholarSync.Application.DTOs.Notices;

namespace ScholarSync.Application.Validators.Notices;

public class CreateNoticeDtoValidator : AbstractValidator<CreateNoticeDto>
{
    public CreateNoticeDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Content is required.");

        RuleFor(x => x.Target)
            .IsInEnum().WithMessage("Invalid notice target value.");

        RuleFor(x => x.AttachmentUrl)
            .MaximumLength(500).WithMessage("Attachment URL must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.AttachmentUrl));

        RuleFor(x => x.ExpiryDate)
            .GreaterThanOrEqualTo(x => x.PublishedDate!.Value)
            .WithMessage("Expiry date must be on or after the published date.")
            .When(x => x.ExpiryDate.HasValue && x.PublishedDate.HasValue);
    }
}
