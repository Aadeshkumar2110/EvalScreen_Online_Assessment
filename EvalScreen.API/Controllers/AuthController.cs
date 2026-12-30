using EvalScreen.API.Interfaces;
using EvalScreen.API.Models.DTOs;
using EvalScreen.API.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EvalScreen.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;

        public AuthController(UserManager<ApplicationUser> _userManager, ITokenService _tokenService)
        {
            this._userManager = _userManager;
            this._tokenService = _tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (ModelState.IsValid)
            {
                var isEmailExisting = await _userManager.FindByEmailAsync(model.Email);
                if (isEmailExisting != null)
                {
                    return BadRequest(new { Message = "Email already exists. " });
                }
                var username = model.Email.Split('@')[0];
                var isUserExists = await _userManager.FindByNameAsync(username);

                if (isUserExists != null)
                {
                    return BadRequest(new { Message = "Username already exists." });
                }
             
                var user = new ApplicationUser
                {
                    FName = model.FName,
                    LName = model.LName,
                    UserName = username,
                    Email= model.Email,
                    PhoneNumber= model.PhoneNumber,
                   
                };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    var roleResult = await _userManager.AddToRoleAsync(user, "Admin");
                    if (!roleResult.Succeeded)
                    {
                        await _userManager.DeleteAsync(user);
                        return BadRequest(roleResult.Errors);
                    }
                    return Ok(new 
                    {
                        Message = "User Successfully Register." ,
                        UserId = user.Id,
                        Email = user.Email,
                        role="Admin"
                    });
                }
                return BadRequest(new { Errors = result.Errors.Select(x => x.Description) });
            }
            return BadRequest();
        }


       [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (ModelState.IsValid)
            {
                var isUser = await _userManager.FindByEmailAsync(model.Email);
                if(isUser == null)
                {
                    return Unauthorized(new
                    {
                        Message = "Invalid Email or Password."
                    });
                }

                var isPassword = await _userManager.CheckPasswordAsync(isUser, model.Password);
                if (!isPassword)
                {
                    return Unauthorized(new
                    {
                        Message = "Invalid Email or Password."
                    });
                }

                var roles = await _userManager.GetRolesAsync(isUser);
                var token = _tokenService.GenerateToken(isUser, roles,model.RememberMe);
                var expiry = model.RememberMe ? DateTime.UtcNow.AddDays(7) : DateTime.UtcNow.AddMinutes(60);

                return Ok(new
                {
                    Message = "User Successfully Login",
                    Token = token,
                    Expiration = expiry,
                    RememberMe = model.RememberMe,
                    User = new
                    {
                        isUser.Id,
                        isUser.FName,
                        isUser.LName,
                        isUser.UserName,
                        isUser.Email,
                        isUser.PhoneNumber,
                        Roles = roles
                    }
                });

            }
            return BadRequest();
        }

    }
}
