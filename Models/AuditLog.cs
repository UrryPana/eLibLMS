namespace eLibrary.Models;

public static class ActionCategories
{
    public const string Security = "SECURITY";
    public const string Catalog = "CATALOG";
    public const string Circulation = "CIRCULATION";
    public const string UserMgmt = "USER_MGMT";
    public const string Config = "CONFIG";
}

public class AuditLog
{
    public int LogId { get; set; }
    public int? ActorUserId { get; set; }
    public string ActionCategory { get; set; } = ActionCategories.Circulation;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Navigation
    public User? ActorUser { get; set; }
}
