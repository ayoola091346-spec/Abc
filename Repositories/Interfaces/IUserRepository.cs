using Abc.Models;

namespace Abc.Repositories.Interfaces
{
    public interface IUserRepository
    {
        void Add(User user);
        User? GetUser(string email);
        bool? IsExist(string email);
    }
}