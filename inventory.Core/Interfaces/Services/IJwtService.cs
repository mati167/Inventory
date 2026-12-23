using Inventory.Core.Entities.DAO;

namespace Inventory.Core.Interfaces.Services
{
    public interface IJwtService
    {
        (string Token, DateTime Expiration) GenerateToken(Administrator user);
    }
}
