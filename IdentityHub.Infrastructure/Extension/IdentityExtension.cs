using IdentityHub.Application.Exception;
using Microsoft.AspNetCore.Identity;

namespace IdentityHub.Infrastructure.Extension;

public static class IdentityExtension
{
    public static void CMX_GenerateExceptionIdentityResult(this IdentityResult identityResult)
    {
        if (!identityResult.Succeeded && identityResult.Errors.Any()) return;

        var messages = string.Join("\n", identityResult.Errors.Select(x => x.Description));
        throw new BadRequestException(messages);
    }
    public static void CMX_GenerateExceptionSigninResult(this SignInResult signInResult)
    {
        if (signInResult.Succeeded) return;

        if (signInResult.IsLockedOut)
            throw new BadRequestException("The user is locked out.");

        if (signInResult.IsNotAllowed)
            throw new BadRequestException("Login is not allowed for this user.");

        if (signInResult.RequiresTwoFactor)
            throw new BadRequestException("Login requires two-factor authentication.");

        // Any other failure
        throw new BadRequestException("Login failed. Invalid credentials.");
    }
}
