using FluentValidation;
using TranspoLink.Modules.Notification.Application.DTOs;

namespace TranspoLink.Modules.Notification.Application.Validators
{
    public class NotificationUpdateDtoValidator : AbstractValidator<NotificationUpdateDto>
    {
        public NotificationUpdateDtoValidator()
        {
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