using FluentValidation;
using TranspoLink.Modules.Notification.Application.DTOs;

namespace TranspoLink.Modules.Notification.Application.Validators
{
    public class NotificationCreateDtoValidator : AbstractValidator<NotificationCreateDto>
    {
        public NotificationCreateDtoValidator()
        {
            RuleFor(x => x.UserID)
                .NotEmpty().WithMessage("UserID is required.");

            RuleFor(x => x.EntityID)
                .NotEmpty().WithMessage("EntityID is required.");

            RuleFor(x => x.Message)
                .NotEmpty().WithMessage("Message is required.")
                .MaximumLength(500).WithMessage("Message cannot exceed 500 characters.");

            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Category is required.")
                .Must(c => c == "Incident" || c == "Transport" || c == "Compliance")
                .WithMessage("Category must be Incident, Transport, or Compliance.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid status value.");
        }
    }
}