namespace AgentTaskBoard.Api.Domain;

public class TaskItem
{
    public int Id { get; set; }
    public required string Key { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public TaskItemStatus Status { get; set; }
    public string? Phase { get; set; }
    public string? Route { get; set; }
    public string? SpecGate { get; set; }
    public string? PlanGate { get; set; }
    public bool Blocked { get; set; }
    public string? BlockedReason { get; set; }
    public string? NextStep { get; set; }
    public string? Branch { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}
