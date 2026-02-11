using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using Abc.Context;
using Abc.Models;
using Abc.Repositories.Implementations;
using Abc.Repositories.Interfaces;
using Abc.Services.Interfaces;

namespace Abc.Services.Implementation
{
    public class StudentService : IStudentService
    {
        IStudentRepository studentRepository = new StudentRepository();
        IUserRepository userRepository = new UserRepository();
        public Student? CreateStudent(string name, string email, string address, string password)
        {
            var IsExist = userRepository.IsExist(email);
           if ( IsExist)
            {
                return null;
            }
            User user = new User
            {
                Id = AbcContext.Users.Count + 1,
                Email = email,
                Password = password,
                Role = "student",

            };
            userRepository.Add(user);
            
            Student student = new Student()
            {
                Id = AbcContext.Students.Count + 1,
                Name = name,
                Email = email,
                Address = address,
            };
            studentRepository.Add(student);
            return student;
        }

    }
}