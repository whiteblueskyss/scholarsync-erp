namespace ScholarSync.Application.Common.Helpers;

public static class EmployeeIdGenerator
{
    /// <summary>
    /// Generates a teacher ID in the format TCH-{year}-{sequence:D4}, e.g. TCH-2024-0001.
    /// </summary>
    public static string GenerateTeacherId(int year, int sequenceNumber)
        => $"TCH-{year}-{sequenceNumber:D4}";

    /// <summary>
    /// Generates a staff ID in the format STF-{year}-{sequence:D4}, e.g. STF-2024-0001.
    /// </summary>
    public static string GenerateStaffId(int year, int sequenceNumber)
        => $"STF-{year}-{sequenceNumber:D4}";
}
