using AgentTaskBoard.Api.Application.Requests;
using FluentValidation;

namespace AgentTaskBoard.Api.Application.Validators;

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(r => r.Key).NotEmpty();
        RuleFor(r => r.Title).NotEmpty().MaximumLength(200);
        RuleFor(r => r.Description).NotEmpty().MaximumLength(10000);
        RuleFor(r => r.Phase).MaximumLength(500);
        RuleFor(r => r.Route).MaximumLength(500);
    }
}
