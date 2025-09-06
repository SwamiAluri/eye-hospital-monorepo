using Auth.Service.Models;

namespace Auth.Service.Services
{
    public interface ITokenService
    {
        string CreateToken(ApplicationUser user, IList<string> roles);
    }
}
