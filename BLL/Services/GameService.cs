using AutoMapper;
using BLL.DTOs;
using BLL.Models;
using DLL.Repositories.Interfaces;
using Domain.Entities;

namespace BLL.Services
{
    public class GameService(IGameRepository<Game> repository, IMapper mapper)
    {
        public async Task<Result> AddAsync(GameCreateDTO dto)
        {
            if (dto is null)
                return new Result { Succeed = false, Errors = ["Game data cannot be null."] };

            if (string.IsNullOrWhiteSpace(dto.Title))
                return new Result { Succeed = false, Errors = ["Game title is required."] };

            var normalizedTitle = dto.Title.Trim();
            var existingGame = await repository.GetByTitleAsync(normalizedTitle);
            if (existingGame is not null)
                return new Result { Succeed = false, Errors = [$"Game '{normalizedTitle}' already exists."] };

            var game = mapper.Map<Game>(dto);
            game.Title = normalizedTitle;
            game.RequiredAccessLevel = NormalizeAccessLevel(dto.RequiredAccessLevel);
            if (game.CreatedAt == default)
                game.CreatedAt = DateTime.UtcNow;

            var added = await repository.AddAsync(game);
            return added
                ? new Result { Succeed = true }
                : new Result { Succeed = false, Errors = ["Failed to save game to database."] };
        }

        public async Task<Result<List<GameResponceDTO>>> GetAllAsync(string userAccessLevel)
        {
            var games = await repository.GetAllAsync() ?? [];
            var userRank = GetAccessRank(userAccessLevel);

            var available = games
                .Where(g => GetAccessRank(g.RequiredAccessLevel) <= userRank)
                .ToList();

            return new Result<List<GameResponceDTO>>
            {
                Succeed = true,
                Data = mapper.Map<List<GameResponceDTO>>(available)
            };
        }

        public async Task<Result<GameResponceDTO>> GetByIdAsync(int id, string userAccessLevel)
        {
            if (id <= 0)
                return new Result<GameResponceDTO> { Succeed = false, Errors = ["Invalid game id."] };

            var game = await repository.GetByIdAsync(id);
            if (game is null)
                return new Result<GameResponceDTO> { Succeed = false, Errors = [$"Game with id {id} was not found."] };

            if (GetAccessRank(game.RequiredAccessLevel) > GetAccessRank(userAccessLevel))
                return new Result<GameResponceDTO>
                {
                    Succeed = false,
                    Errors = [$"Access denied. Required level: '{game.RequiredAccessLevel}', your level: '{NormalizeAccessLevel(userAccessLevel)}'."]
                };

            return new Result<GameResponceDTO>
            {
                Succeed = true,
                Data = mapper.Map<GameResponceDTO>(game)
            };
        }

        public async Task<Result<List<GameResponceDTO>>> GetByTitleAsync(string title, string userAccessLevel)
        {
            if (string.IsNullOrWhiteSpace(title))
                return new Result<List<GameResponceDTO>> { Succeed = false, Errors = ["Title cannot be empty."] };

            var normalized = title.Trim().ToLower();
            var games = await repository.GetAllAsync() ?? [];
            var userRank = GetAccessRank(userAccessLevel);

            var matches = games
                .Where(g => GetAccessRank(g.RequiredAccessLevel) <= userRank && g.Title.ToLower().Contains(normalized))
                .ToList();

            return new Result<List<GameResponceDTO>>
            {
                Succeed = true,
                Data = mapper.Map<List<GameResponceDTO>>(matches)
            };
        }

        public async Task<Result<List<GameResponceDTO>>> GetAllByGenreAsync(string genre, string userAccessLevel)
        {
            if (string.IsNullOrWhiteSpace(genre))
                return new Result<List<GameResponceDTO>> { Succeed = false, Errors = ["Genre cannot be empty."] };

            var games = await repository.GetAllByGenre(genre.Trim());
            var userRank = GetAccessRank(userAccessLevel);

            var available = (games ?? [])
                .OfType<Game>()
                .Where(g => GetAccessRank(g.RequiredAccessLevel) <= userRank)
                .ToList();

            return new Result<List<GameResponceDTO>>
            {
                Succeed = true,
                Data = mapper.Map<List<GameResponceDTO>>(available)
            };
        }

        public async Task<Result<List<GameResponceDTO>>> GetAllByAccessLevelAsync(string requestedAccessLevel, string userAccessLevel)
        {
            if (string.IsNullOrWhiteSpace(requestedAccessLevel))
                return new Result<List<GameResponceDTO>> { Succeed = false, Errors = ["Access level cannot be empty."] };

            var requestedRank = GetAccessRank(requestedAccessLevel);
            var userRank = GetAccessRank(userAccessLevel);

            if (requestedRank > userRank)
            {
                return new Result<List<GameResponceDTO>>
                {
                    Succeed = true,
                    Data = []
                };
            }

            var games = await repository.GetAllByAccessLevel(requestedAccessLevel.Trim());
            var available = (games ?? [])
                .OfType<Game>()
                .Where(g => GetAccessRank(g.RequiredAccessLevel) <= userRank)
                .ToList();

            return new Result<List<GameResponceDTO>>
            {
                Succeed = true,
                Data = mapper.Map<List<GameResponceDTO>>(available)
            };
        }

        private static int GetAccessRank(string? accessLevel) => accessLevel?.Trim().ToLowerInvariant() switch
        {
            "premium" => 2,
            "standard" => 1,
            _ => 0
        };

        private static string NormalizeAccessLevel(string? accessLevel) => accessLevel?.Trim().ToLowerInvariant() switch
        {
            "premium" => "Premium",
            "standard" => "Standard",
            _ => "Free"
        };
    }
}
