using AutoMapper;
using BLL.DTOs;
using BLL.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UI.Contracts.Game;

namespace UI.Controllers
{
    [Route("api/games")]
    [ApiController]
    public class GameController(GameService gameService, UserManager<User> userManager, IMapper mapper) : ControllerBase
    {
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] GameCreateRequest request)
        {
            var dto = mapper.Map<GameCreateDTO>(request);
            var result = await gameService.AddAsync(dto);

            if (!result.Succeed)
                return BadRequest(result.Errors);

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetCatalog()
        {
            var accessLevel = await GetUserAccessLevelFromSubAsync();
            if (accessLevel is null)
                return Unauthorized("Invalid or missing 'sub' claim.");

            var result = await gameService.GetAllAsync(accessLevel);
            if (!result.Succeed)
                return BadRequest(result.Errors);

            return Ok(mapper.Map<List<GameResponce>>(result.Data));
        }

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var accessLevel = await GetUserAccessLevelFromSubAsync();
            if (accessLevel is null)
                return Unauthorized("Invalid or missing 'sub' claim.");

            var result = await gameService.GetByIdAsync(id, accessLevel);
            if (!result.Succeed)
                return BadRequest(result.Errors);

            return Ok(mapper.Map<GameResponce>(result.Data));
        }

        [HttpGet("search")]
        [Authorize]
        public async Task<IActionResult> SearchByTitle([FromQuery] string title)
        {
            var accessLevel = await GetUserAccessLevelFromSubAsync();
            if (accessLevel is null)
                return Unauthorized("Invalid or missing 'sub' claim.");

            var result = await gameService.GetByTitleAsync(title, accessLevel);
            if (!result.Succeed)
                return BadRequest(result.Errors);

            return Ok(mapper.Map<List<GameResponce>>(result.Data));
        }

        [HttpGet("by-genre")]
        [Authorize]
        public async Task<IActionResult> GetByGenre([FromQuery] string genre)
        {
            var accessLevel = await GetUserAccessLevelFromSubAsync();
            if (accessLevel is null)
                return Unauthorized("Invalid or missing 'sub' claim.");

            var result = await gameService.GetAllByGenreAsync(genre, accessLevel);
            if (!result.Succeed)
                return BadRequest(result.Errors);

            return Ok(mapper.Map<List<GameResponce>>(result.Data));
        }

        [HttpGet("by-access-level")]
        [Authorize]
        public async Task<IActionResult> GetByAccessLevel([FromQuery] string accessLevel)
        {
            var userAccessLevel = await GetUserAccessLevelFromSubAsync();
            if (userAccessLevel is null)
                return Unauthorized("Invalid or missing 'sub' claim.");

            var result = await gameService.GetAllByAccessLevelAsync(accessLevel, userAccessLevel);
            if (!result.Succeed)
                return BadRequest(result.Errors);

            return Ok(mapper.Map<List<GameResponce>>(result.Data));
        }

        private async Task<string?> GetUserAccessLevelFromSubAsync()
        {
            var sub = User?.FindFirst("Sub")?.Value
                      ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(sub))
                return null;

            var user = await userManager.FindByIdAsync(sub);
            if (user is null)
                return null;

            return string.IsNullOrWhiteSpace(user.AccessLevel) ? "Free" : user.AccessLevel;
        }
    }
}
