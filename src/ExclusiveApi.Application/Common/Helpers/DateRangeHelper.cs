namespace ExclusiveApi.Application.Common.Helpers;

public static class DateRangeHelper
{
    private static readonly DateTime DefaultStartDate = new(1900, 1, 1);
    private static readonly DateTime DefaultEndDate = new(3000, 1, 1);

    public static DateTime ResolveStartDate(string? startDate)
    {
        if (string.IsNullOrWhiteSpace(startDate))
            return DefaultStartDate;

        if (DateTime.TryParse(startDate, out var parsed))
            return parsed;

        throw new ArgumentException("Invalid startDate format.");
    }

    public static DateTime ResolveEndDate(string? endDate)
    {
        if (string.IsNullOrWhiteSpace(endDate))
            return DefaultEndDate;

        if (DateTime.TryParse(endDate, out var parsed))
            return parsed.Date.AddDays(1).AddTicks(-1);

        throw new ArgumentException("Invalid endDate format.");
    }
}
