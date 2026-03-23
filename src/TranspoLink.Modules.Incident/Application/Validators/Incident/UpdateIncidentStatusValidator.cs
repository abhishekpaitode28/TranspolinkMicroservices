using FluentValidation;
using TranspoLink.Modules.Incident.Application.DTOs;

namespace TranspoLink.Modules.Incident.Application.Validators.Incident;

public class UpdateIncidentStatusValidator : AbstractValidator<UpdateIncidentStatusDto>
{
	public UpdateIncidentStatusValidator()
	{
		RuleFor(x => x.Status)
			.IsInEnum().WithMessage("Status must be Open, Pending, Resolved, Closed, or Cancelled.");
	}
}