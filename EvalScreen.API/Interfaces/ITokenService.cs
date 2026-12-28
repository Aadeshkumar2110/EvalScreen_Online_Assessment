using EvalScreen.API.Models.Entities;

namespace EvalScreen.API.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(ApplicationUser user, IList<string> roles, bool rememberMe);
    }
}
