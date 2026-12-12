using AutoMapper;
using BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using UI.Contracts.User;

namespace UI.Controllers
{
    [Route("api/profile")]
    [ApiController]
    public class UserProfileController(UserProfileService userProfileService, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<UserProfileResponce>> GetCurrentUserProfile()
        {
            var userProfile = await userProfileService.GetUserProfileById(User.FindFirst("sub").Value);
            if (userProfile.Succeed)
            {
                Log.Information("User profile retrieved successfully");
                return Ok(mapper.Map<UserProfileResponce>(userProfile.Data));
            }
            else
            {
                Log.Warning("Failed to retrieve user profile for user ID: {UserId}", User.FindFirst("sub").Value);
                return NotFound(userProfile.Errors);
            }
        }
    }
}
