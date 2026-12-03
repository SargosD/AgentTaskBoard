using AgentTaskBoard.Api.Application.Requests;
using AgentTaskBoard.Api.Domain;
using FluentValidation;

namespace AgentTaskBoard.Api.Application.Validators;

public class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskRequestValidator()
    {
        RuleFor(r => r.Key).NotEmpty();
        RuleFor(r => r.Status).IsEnumName(typeof(TaskItemStatus), caseSensitive: false);
        RuleFor(r => r.Title).NotEmpty().MaximumLength(200).When(r => r.Title is not null);
        RuleFor(r => r.Description).NotEmpty().MaximumLength(10000).When(r => r.Description is not null);
        RuleFor(r => r.Phase).MaximumLength(500);
        RuleFor(r => r.Route).MaximumLength(500);
        RuleFor(r => r.SpecGate).MaximumLength(500);
        RuleFor(r => r.PlanGate).MaximumLength(500);
        RuleFor(r => r.BlockedReason).MaximumLength(500);
        RuleFor(r => r.NextStep).MaximumLength(500);
        RuleFor(r => r.Branch).MaximumLength(500);
        RuleFor(r => r)
            .Must(HaveChanges)
            .WithName("request")
            .WithMessage("update_task needs at least one field to change");
    }

    private static bool HaveChanges(UpdateTaskRequest r) =>
        r.Status is not null || r.Title is not null || r.Description is not null || r.Phase is not null
        || r.Route is not null || r.SpecGate is not null || r.PlanGate is not null || r.Blocked is not null
        || r.BlockedReason is not null || r.NextStep is not null || r.Branch is not null;
}
