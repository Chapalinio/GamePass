using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DLL.Repositories.Interfaces
{
    public class GameRepository(Context.DbContext context) : IGameRepository<Game>
    {
        public async Task<bool> AddAsync(Game data)
        {
            if (data is null)
                return false;

            await context.Games.AddAsync(data);
            var affectedRows = await context.SaveChangesAsync();
            return affectedRows > 0;
        }

        public async Task<List<Game>> GetAllAsync()
        {
            return await context.Games
                .AsNoTracking()
                .OrderBy(g => g.Title)
                .ToListAsync();
        }

        public async Task<List<Game>> GetAllByAccessLevel(string accessLevel)
        {
            if (string.IsNullOrWhiteSpace(accessLevel))
                return [];

            var normalized = accessLevel.Trim().ToLower();

            return await context.Games
                .AsNoTracking()
                .Where(g => g.RequiredAccessLevel.ToLower() == normalized)
                .ToListAsync();
        }

        public async Task<List<Game>> GetAllByGenre(string genre)
        {
            if (string.IsNullOrWhiteSpace(genre))
                return [];

            var normalized = genre.Trim().ToLower();

            return await context.Games
                .AsNoTracking()
                .Where(g => g.Genre.ToLower() == normalized)
                .ToListAsync();
        }

        public async Task<Game?> GetByIdAsync(int id)
        {
            return await context.Games
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<Game?> GetByTitleAsync(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return null;

            var normalized = title.Trim().ToLower();

            return await context.Games
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Title.ToLower() == normalized);
        }
    }
}
