using System.Text.Json.Serialization;

namespace AgentTaskBoard.Api.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<TaskItemStatus>))]
public enum TaskItemStatus
{
    ToDo,
    InProgress,
    Done
}
