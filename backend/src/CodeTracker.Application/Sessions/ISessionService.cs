using CodeTracker.Application.Sessions.Dtos;

namespace CodeTracker.Application.Sessions;

public interface ISessionService
{
    Task<IReadOnlyList<SessionDto>> GetAllAsync(DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<SessionDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<SessionDto> CreateAsync(CreateSessionRequest request, CancellationToken ct = default);
    Task<SessionDto> UpdateAsync(Guid id, UpdateSessionRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
