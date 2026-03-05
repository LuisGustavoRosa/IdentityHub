namespace IdentityHub.Application.Exception;

public class BadRequestException(string message) : ApplicationException(message)
{
}
