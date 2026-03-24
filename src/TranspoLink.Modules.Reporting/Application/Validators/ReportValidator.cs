using FluentValidation;
using TranspoLink.Modules.Reporting.Application.DTOs;

namespace TranspoLink.Modules.Reporting.Application.Validators;

public class ReportValidator : AbstractValidator<ReportDto>
{
    public ReportValidator()
    {
        RuleFor(x => x.Scope)
            .NotEmpty().WithMessage("Scope is required.")
            .Must(scope => new[] { "Incident", "Traffic", "Transport" }.Contains(scope))
            .WithMessage("Scope must be either 'Incident', 'Traffic', or 'Transport'.");

        RuleFor(x => x.Metrics)
            .NotEmpty().WithMessage("Metrics data cannot be empty.");

        RuleFor(x => x.GeneratedDate)
            .LessThanOrEqualTo(DateTime.Now).WithMessage("Report date cannot be in the future.");
    }
}