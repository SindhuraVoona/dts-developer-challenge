namespace DtsDeveloperChallenge.API.Models;

public static class TaskStatusValues
{
    public const string Pending = "Pending";
    public const string InProgress = "In Progress";
    public const string Completed = "Completed";

    private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        Pending,
        InProgress,
        Completed
    };

    public static bool IsValid(string? value) => !string.IsNullOrWhiteSpace(value) && Allowed.Contains(value);
}
