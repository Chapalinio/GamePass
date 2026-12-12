using Domain.Entities;

namespace DLL.Repositories.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken refreshToken);
        Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);
        Task<bool> RotateTokenAsync(string oldTokenHash, string newTokenHash);
        Task RevokeAsync(string hash);
        Task SaveChangesAsync();
    }
}
