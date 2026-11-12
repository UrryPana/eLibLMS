namespace eLibrary.Models;

public class SystemSetting
{
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public static class SettingKeys
{
    public const string MaxBorrowDays = "MaxBorrowDays";
    public const string MaxBooksPerStudent = "MaxBooksPerStudent";
    public const string DailyFineRate = "DailyFineRate";
}
