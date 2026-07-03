namespace ScholarSync.Application.Common.Helpers;

public static class StudentIdGenerator
{
    private const string Prefix = "SS";

    /// <summary>
    /// Generates a unique student ID in the format SS-{year}-{sequence:D5}
    /// e.g. SS-2024-00001
    /// </summary>
    public static string Generate(int year, int sequenceNumber)
        => $"{Prefix}-{year}-{sequenceNumber:D5}";
}
