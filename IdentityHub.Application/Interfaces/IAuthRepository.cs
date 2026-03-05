using IdentityHub.Application.Commands;
using IdentityHub.Application.Dtos;

namespace IdentityHub.Application.Interfaces;

public interface IAuthRepository
{
    Task<LoginResponse> Login(LoginCommand loginCommand);
    Task<Guid> Register(RegisterCommand registerCommand);
}
