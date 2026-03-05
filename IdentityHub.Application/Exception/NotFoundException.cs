namespace IdentityHub.Application.Exception;

public class NotFoundException(string message) : ApplicationException(message)
{
}
