using AutoMapper;
using BLL.DTOs;
using BLL.Models;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BLL.Services
{
    public class UserProfileService(UserManager<User> userManager, IMapper mapper)
    {
        public async Task<Result<UserProfileDTO>> GetUserProfileById(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            var responce = new Result<UserProfileDTO>();

            if (user == null)
            {
                responce.Succeed = false;
                responce.Errors.Add("User not found");
            }
            else
            {
                responce.Succeed = true;
                responce.Data = mapper.Map<UserProfileDTO>(user);
            }

            return responce;
        }
    }
}
