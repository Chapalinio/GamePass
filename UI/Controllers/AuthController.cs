using AutoMapper;
using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts.User;
using UI.Validators.User;

namespace UI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController(AuthService authService, RegisterRequestValidator registerValidator, LoginRequestValidator loginValidator, IMapper mapper, RefreshTokenRequestValidator refreshValidator) : ControllerBase
    {

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterRequest user)
        {
            var validationResult = await registerValidator.ValidateAsync(user);

            if (validationResult.IsValid)
            {
                var responce = await authService.RegisterUserAsync(mapper.Map<RegisterDTO>(user), user.Password);

                if (responce.Succeed)
                {
                    return Ok();
                }
                else
                {
                    return BadRequest(responce.Errors);
                }
            }
            else
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponce>> LoginAsync([FromBody] LoginRequest req)
        {
            var validationResult = await loginValidator.ValidateAsync(req);

            if (validationResult.IsValid)
            {
                var responce = await authService.LoginAsync(mapper.Map<LoginDTO>(req));

                if (responce.Succeed)
                {
                    return Ok(responce.Data);
                }
                else
                {
                    return BadRequest(responce.Errors);
                }
            }
            else
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }
        }

        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponce>> RefreshTokenAsync([FromBody] RefreshTokenRequest req)
        {
            var validationResult = await refreshValidator.ValidateAsync(req);

            if (validationResult.IsValid)
            {
                var responce = await authService.RefreshTokenAsync(req.RefreshToken);

                if (responce.Succeed)
                {
                    return Ok(responce.Data);
                }
                else
                {
                    return BadRequest(responce.Errors);
                }
            }
            else
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<ActionResult> LogoutAsync([FromBody] RefreshTokenRequest req)
        {
            var validationResult = await refreshValidator.ValidateAsync(req);

            if (validationResult.IsValid)
            {
                var responce = await authService.LogoutAsync(req.RefreshToken);

                if (responce.Succeed)
                {
                    return Ok();
                }
                else
                {
                    return BadRequest(responce.Errors);
                }
            }
            else
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }
        }
    }
}
