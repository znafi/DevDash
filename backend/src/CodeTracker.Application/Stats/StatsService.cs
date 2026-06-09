using CodeTracker.Application.Common.Interfaces;
using CodeTracker.Application.Stats.Dtos;
using CodeTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeTracker.Application.Stats;

public class StatsService : IStatsService
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public StatsService(IApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<StatsOverviewDto> GetOverviewAsync(int days, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        days = Math.Clamp(days, 1, 365);
        var fromUtc = DateTime.UtcNow.Date.AddDays(-(days - 1));

        var sessions = await _db.Sessions
            .AsNoTracking()
            .Where(s => s.UserId == userId && s.StartedAtUtc >= fromUtc)
            .Include(s => s.SessionTags)
            .ThenInclude(st => st.Tag)
            .ToListAsync(ct);

        if (sessions.Count == 0)
            return EmptyOverview(days, fromUtc);

        var totalSessions = sessions.Count;
        var totalMinutes = sessions.Sum(s => s.DurationMinutes);
        var avgSession = (double)totalMinutes / totalSessions;

        var rated = sessions.Where(s => s.ProductivityRating.HasValue).ToList();
        double? avgRating = rated.Count > 0 ? rated.Average(s => s.ProductivityRating!.Value) : null;

        var dailyTotals = BuildDailyTotals(sessions, fromUtc, days);
        var hourlyTotals = BuildHourlyTotals(sessions);
        var tagBreakdown = BuildTagBreakdown(sessions);

        var activeDays = sessions
            .Select(s => DateOnly.FromDateTime(s.StartedAtUtc))
            .Distinct()
            .OrderBy(d => d)
            .ToList();

        var (currentStreak, longestStreak) = ComputeStreaks(activeDays);

        var mostProductiveHour = hourlyTotals
            .OrderByDescending(h => h.TotalMinutes)
            .Select(h => (int?)h.Hour)
            .FirstOrDefault();

        return new StatsOverviewDto(
            totalSessions,
            totalMinutes,
            Math.Round(avgSession, 1),
            avgRating is null ? null : Math.Round(avgRating.Value, 2),
            currentStreak,
            longestStreak,
            mostProductiveHour,
            dailyTotals,
            hourlyTotals,
            tagBreakdown);
    }

    private static List<DailyTotalDto> BuildDailyTotals(List<Session> sessions, DateTime fromUtc, int days)
    {
        var grouped = sessions
            .GroupBy(s => DateOnly.FromDateTime(s.StartedAtUtc))
            .ToDictionary(g => g.Key, g => (Minutes: g.Sum(s => s.DurationMinutes), Count: g.Count()));

        var result = new List<DailyTotalDto>(days);
        var start = DateOnly.FromDateTime(fromUtc);
        for (var i = 0; i < days; i++)
        {
            var date = start.AddDays(i);
            if (grouped.TryGetValue(date, out var v))
                result.Add(new DailyTotalDto(date, v.Minutes, v.Count));
            else
                result.Add(new DailyTotalDto(date, 0, 0));
        }
        return result;
    }

    private static List<HourlyTotalDto> BuildHourlyTotals(List<Session> sessions)
    {
        var grouped = sessions
            .GroupBy(s => s.StartedAtUtc.Hour)
            .ToDictionary(g => g.Key, g => (Minutes: g.Sum(s => s.DurationMinutes), Count: g.Count()));

        var result = new List<HourlyTotalDto>(24);
        for (var hour = 0; hour < 24; hour++)
        {
            if (grouped.TryGetValue(hour, out var v))
                result.Add(new HourlyTotalDto(hour, v.Minutes, v.Count));
            else
                result.Add(new HourlyTotalDto(hour, 0, 0));
        }
        return result;
    }

    private static List<TagBreakdownDto> BuildTagBreakdown(List<Session> sessions)
    {
        return sessions
            .SelectMany(s => s.SessionTags
                .Where(st => st.Tag is not null)
                .Select(st => new { st.Tag!.Id, st.Tag.Name, st.Tag.Color, s.DurationMinutes }))
            .GroupBy(x => new { x.Id, x.Name, x.Color })
            .Select(g => new TagBreakdownDto(
                g.Key.Id,
                g.Key.Name,
                g.Key.Color,
                g.Sum(x => x.DurationMinutes),
                g.Count()))
            .OrderByDescending(t => t.TotalMinutes)
            .ToList();
    }

    private static (int Current, int Longest) ComputeStreaks(List<DateOnly> activeDays)
    {
        if (activeDays.Count == 0)
            return (0, 0);

        var longest = 1;
        var run = 1;
        for (var i = 1; i < activeDays.Count; i++)
        {
            if (activeDays[i] == activeDays[i - 1].AddDays(1))
                run++;
            else
                run = 1;
            longest = Math.Max(longest, run);
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var current = 0;
        var cursor = today;
        var set = activeDays.ToHashSet();

        // A streak counts if the user logged today or yesterday, then walks backwards.
        if (!set.Contains(cursor))
            cursor = today.AddDays(-1);

        while (set.Contains(cursor))
        {
            current++;
            cursor = cursor.AddDays(-1);
        }

        return (current, longest);
    }

    private static StatsOverviewDto EmptyOverview(int days, DateTime fromUtc)
    {
        var daily = new List<DailyTotalDto>(days);
        var start = DateOnly.FromDateTime(fromUtc);
        for (var i = 0; i < days; i++)
            daily.Add(new DailyTotalDto(start.AddDays(i), 0, 0));

        var hourly = new List<HourlyTotalDto>(24);
        for (var hour = 0; hour < 24; hour++)
            hourly.Add(new HourlyTotalDto(hour, 0, 0));

        return new StatsOverviewDto(
            0, 0, 0, null, 0, 0, null,
            daily, hourly, new List<TagBreakdownDto>());
    }
}
