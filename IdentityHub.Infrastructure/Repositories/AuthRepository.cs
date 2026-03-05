using IdentityHub.Application.Commands;
using IdentityHub.Application.Dtos;
using IdentityHub.Application.Exception;
using IdentityHub.Application.Interfaces;
using IdentityHub.Infrastructure.Extension;
using Microsoft.AspNetCore.Identity;

namespace IdentityHub.Infrastructure.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly UserManager<IdentityUser<Guid>> _userManager;
    private readonly SignInManager<IdentityUser<Guid>> _signInManager;
    private readonly IJwtTokenRepository _jwtService;

    public AuthRepository(
        UserManager<IdentityUser<Guid>> userManager,
        SignInManager<IdentityUser<Guid>> signInManager,
        IJwtTokenRepository jwtService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse> Login(LoginCommand loginCommand)
    {
        var user = await _userManager.FindByEmailAsync(loginCommand.Email) ?? throw new NotFoundException("User not found");
        var result = await _signInManager.CheckPasswordSignInAsync(user, loginCommand.Password, lockoutOnFailure: false);
        result.CMX_GenerateExceptionSigninResult();

        var token = await _jwtService.GenerateToken(user.Id);

        return new LoginResponse
        {
            Token = token,
            Expires = DateTime.UtcNow.AddMinutes(60),
            Username = loginCommand.Email
        };
    }

    public async Task<Guid> Register(RegisterCommand registerCommand)
    {
        var user = new IdentityUser<Guid>
        {
            UserName = registerCommand.Username,
            Email = registerCommand.Email,
            Id = Guid.NewGuid()
        };

        var result = await _userManager.CreateAsync(user, registerCommand.Password);
        result.CMX_GenerateExceptionIdentityResult();
        return user.Id;
    }
}
