using cbre_api.Models;

namespace cbre_api.Services;

public interface ITokenService
{
    string CreateToken(ApplicationUser user, IList<string> roles);
}