using FluentValidation;
using TranspoLink.Modules.Incident.Application.DTOs;

namespace TranspoLink.Modules.Incident.Application.Validators.Incident;

public class CreateIncidentValidator : AbstractValidator<CreateIncidentDto>
{
	public CreateIncidentValidator()
	{
		RuleFor(x => x.Type)
			.IsInEnum().WithMessage("Type must be Accident, Breakdown, or Roadblock.");

		RuleFor(x => x.Location)
			.NotEmpty().WithMessage("Location is required.")
			.MaximumLength(200).WithMessage("Location cannot exceed 200 characters.");

		RuleFor(x => x.Date)
			.NotEmpty().WithMessage("Incident date is required.")
			.LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Incident date cannot be in the future.");
	}
}