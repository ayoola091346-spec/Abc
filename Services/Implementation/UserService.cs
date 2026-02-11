using Abc.Context;
using Abc.Models;
using Abc.Repositories.Implementations;
using Abc.Repositories.Interfaces;
using Abc.Services.Interfaces;

namespace Abc.Services.Implementation
{
    public class UserService : IUserService
    {
       // IUserRepository userRepository = new UserRepository();
        
        public User? Login(string email, string Password)
        {
            foreach(var item in AbcContext.Users) 
            {
                if(item.Email == email ||  item.Password == Password)
                {
                    return item;
                }
            }
            return null;
        }
        
        
    }
}