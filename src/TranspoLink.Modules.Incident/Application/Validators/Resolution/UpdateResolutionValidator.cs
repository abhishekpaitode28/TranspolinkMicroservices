using FluentValidation;
using TranspoLink.Modules.Incident.Application.DTOs;

namespace TranspoLink.Modules.Incident.Application.Validators.Resolution;

public class UpdateResolutionValidator : AbstractValidator<UpdateResolutionDto>
{
	public UpdateResolutionValidator()
	{
		RuleFor(x => x.Actions)
			.NotEmpty().WithMessage("Actions taken are required.")
			.MaximumLength(500).WithMessage("Actions cannot exceed 500 characters.");

		RuleFor(x => x.Date)
			.NotEmpty().WithMessage("Resolution date is required.");
	}
}