using FluentValidation;

namespace RentalSoftware.Application.Software.Commands.UploadSoftware;

public class UploadSoftwareValidator : AbstractValidator<UploadSoftwareCommand>
{
    private static readonly string[] AllowedExtensions = { ".exe", ".msi", ".zip", ".rar", ".7z" };

    public UploadSoftwareValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Version).NotEmpty().MaximumLength(50);

        RuleFor(x => x.OriginalFileName)
            .NotEmpty()
            .Must(f => AllowedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .WithMessage($"File extension must be one of: {string.Join(", ", AllowedExtensions)}");

        RuleFor(x => x.FileSize).GreaterThan(0).WithMessage("File is empty.");
    }
}