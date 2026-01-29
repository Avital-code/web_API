using Enteties;

namespace Services
{
    public interface IPasswordServices
    {
        PassEntity GetStrength(string password);
    }
}