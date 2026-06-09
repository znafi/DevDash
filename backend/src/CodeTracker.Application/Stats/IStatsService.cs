using CodeTracker.Application.Stats.Dtos;

namespace CodeTracker.Application.Stats;

public interface IStatsService
{
    /// <summary>Builds the dashboard overview for the current user over the last <paramref name="days"/> days.</summary>
    Task<StatsOverviewDto> GetOverviewAsync(int days, CancellationToken ct = default);
}
