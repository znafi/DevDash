namespace CodeTracker.Application.Stats.Dtos;

public record DailyTotalDto(DateOnly Date, int TotalMinutes, int SessionCount);

public record HourlyTotalDto(int Hour, int TotalMinutes, int SessionCount);

public record TagBreakdownDto(Guid TagId, string Name, string Color, int TotalMinutes, int SessionCount);

public record StatsOverviewDto(
    int TotalSessions,
    int TotalMinutes,
    double AverageSessionMinutes,
    double? AverageProductivityRating,
    int CurrentStreakDays,
    int LongestStreakDays,
    int? MostProductiveHour,
    IReadOnlyList<DailyTotalDto> DailyTotals,
    IReadOnlyList<HourlyTotalDto> HourlyTotals,
    IReadOnlyList<TagBreakdownDto> TagBreakdown);
