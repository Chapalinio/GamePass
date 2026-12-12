using DLL.Repositories.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DLL.Repositories
{
    public class RefreshTokenRepository(Context.DbContext context) : IRefreshTokenRepository
    {
        public async Task AddAsync(RefreshToken refreshToken)
        {
            await context.AddAsync(refreshToken);
            await SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash)
        {
            return await context.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
        }

        public async Task RevokeAsync(string hash)
        {
            var refreshToken = await GetByTokenHashAsync(hash);
            if (refreshToken != null)
            {
                refreshToken.RevokeAtUtc = DateTime.UtcNow;
                context.Update(refreshToken);
                await SaveChangesAsync();
            }
        }

        public async Task<bool> RotateTokenAsync(string oldTokenHash, string newTokenHash)
        {
            var count = await context.RefreshTokens.Where(x => x.TokenHash == oldTokenHash &&
            x.RevokeAtUtc == null && x.ExpiresAtUtc > DateTime.UtcNow).ExecuteUpdateAsync(setters => setters.SetProperty(rt => rt.TokenHash, newTokenHash));

            if (count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
