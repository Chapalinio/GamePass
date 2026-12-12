using AutoMapper;
using BLL.DTOs;
using BLL.Models;
using DLL.Repositories;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BLL.Services
{
    public class AuthService(UserManager<User> userManager, SignInManager<User> signInManager, IMapper mapper, JwtTokenService tokenService, RefreshTokenRepository refreshTokenRepository)
    {
        public async Task<Result> RegisterUserAsync(RegisterDTO user, string password)
        {
            var responce = new Result();
            user.AccessLevel = "Free";
            var result = await userManager.CreateAsync(mapper.Map<User>(user), password);

            if (result.Succeeded)
            {
                var createdUser = await userManager.FindByEmailAsync(user.Email);
                await userManager.AddToRoleAsync(createdUser, "User");
                responce.Succeed = true;
                responce.Errors = [];
            }
            else
            {
                responce.Succeed = false;
                responce.Errors = result.Errors.Select(e => e.Description).ToList();
            }

            return responce;
        }

        public async Task<Result<LoginResponceDTO>> LoginAsync(LoginDTO user)
        {
            var responce = new Result<LoginResponceDTO>();

            var userToLogin = await userManager.FindByEmailAsync(user.Login);

            if (userToLogin == null)
            {
                userToLogin = await userManager.FindByNameAsync(user.Login);
            }

            if (userToLogin == null)
            {
                responce.Succeed = false;
                responce.Errors.Add("Invalid login or password.");
            }
            else
            {
                var passwordCheck = await signInManager.CheckPasswordSignInAsync(userToLogin, user.Password, false);

                if (passwordCheck.Succeeded)
                {
                    responce.Succeed = true;
                    responce.Data = await CreateSessionAsync(userToLogin);
                }
                else
                {
                    responce.Succeed = false;
                    responce.Errors.Add("Invalid login or password.");
                }
            }

            return responce;
        }

        public async Task<Result<LoginResponceDTO>> RefreshTokenAsync(string refreshToken)
        {
            var responce = new Result<LoginResponceDTO>() { Succeed = true };
            var hashedRefreshToken = await tokenService.HashRefreshTokenAsync(refreshToken);
            var existingRefreshToken = await refreshTokenRepository.GetByTokenHashAsync(hashedRefreshToken);

            if (existingRefreshToken == null || existingRefreshToken.RevokeAtUtc != null || existingRefreshToken.ExpiresAtUtc <= DateTime.UtcNow)
            {
                responce.Succeed = false;
                responce.Errors.Add("Invalid refresh token.");
                return responce;
            }

            var user = await userManager.FindByIdAsync(existingRefreshToken.UserId);

            if (user == null)
            {
                responce.Succeed = false;
                responce.Errors.Add("User not found.");
                return responce;
            }

            var stamp = await userManager.GetSecurityStampAsync(user);

            if (stamp != existingRefreshToken.SecurityStamp)
            {
                responce.Succeed = false;
                responce.Errors.Add("Invalid refresh token.");
                return responce;
            }

            if (await userManager.IsLockedOutAsync(user))
            {
                responce.Succeed = false;
                responce.Errors.Add("User is locked out.");
                return responce;
            }

            if (!await signInManager.CanSignInAsync(user))
            {
                responce.Succeed = false;
                responce.Errors.Add("Cannot sign in with the provided credentials.");
                return responce;
            }

            var newRefreshToken = await tokenService.CreateRefreshTokenAsync();
            var newHashedRefreshToken = await tokenService.HashRefreshTokenAsync(newRefreshToken);
            var rotationSuccess = await refreshTokenRepository.RotateTokenAsync(hashedRefreshToken, newHashedRefreshToken);

            if (!rotationSuccess)
            {
                responce.Succeed = false;
                responce.Errors.Add("Failed to rotate refresh token.");
                return responce;
            }

            if (responce.Succeed)
            {
                var roles = await userManager.GetRolesAsync(user);
                responce.Data = await tokenService.CreateTokenAsync(user, roles.ToList());

                responce.Data.RefreshToken = newRefreshToken;
                responce.Data.RefreshTokenExpiresAtUtc = DateTime.UtcNow.AddDays(7);
                return responce;
            }

            return responce;
        }

        public async Task<Result> LogoutAsync(string refreshToken)
        {
            var responce = new Result();
            var hashedRefreshToken = await tokenService.HashRefreshTokenAsync(refreshToken);
            var existingRefreshToken = await refreshTokenRepository.GetByTokenHashAsync(hashedRefreshToken);

            if (existingRefreshToken == null || existingRefreshToken.RevokeAtUtc != null || existingRefreshToken.ExpiresAtUtc <= DateTime.UtcNow)
            {
                responce.Succeed = false;
                responce.Errors.Add("Invalid refresh token.");
                return responce;
            }
            else
            {
                responce.Succeed = true;
                await refreshTokenRepository.RevokeAsync(hashedRefreshToken);
                return responce;
            }
        }

        private async Task<LoginResponceDTO> CreateSessionAsync(User user)
        {
            var roles = await userManager.GetRolesAsync(user);
            var responce = await tokenService.CreateTokenAsync(user, roles.ToList());
            var refreshToken = await tokenService.CreateRefreshTokenAsync();

            var session = new RefreshToken
            {
                TokenHash = await tokenService.HashRefreshTokenAsync(refreshToken),
                CreatedAtUtc = DateTime.UtcNow,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
                SecurityStamp = await userManager.GetSecurityStampAsync(user),
                UserId = user.Id,
            };

            await refreshTokenRepository.AddAsync(session);

            responce.RefreshToken = refreshToken;
            responce.RefreshTokenExpiresAtUtc = session.ExpiresAtUtc;

            return responce;
        }
    }
}
