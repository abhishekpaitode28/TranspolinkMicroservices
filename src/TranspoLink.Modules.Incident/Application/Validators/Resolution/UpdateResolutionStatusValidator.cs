using FluentValidation;
using TranspoLink.Modules.Incident.Application.DTOs;

namespace TranspoLink.Modules.Incident.Application.Validators.Resolution;

public class UpdateResolutionStatusValidator : AbstractValidator<UpdateResolutionStatusDto>
{
	public UpdateResolutionStatusValidator()
	{
		RuleFor(x => x.Status)
			.IsInEnum().WithMessage("Status must be Pending, Resolved, or Closed.");
	}
}