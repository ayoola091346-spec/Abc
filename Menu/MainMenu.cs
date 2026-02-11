using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Abc.Models;
using Abc.Services.Implementation;
using Abc.Services.Interfaces;

namespace Abc.Menu
{
    public class MainMenu
    {
        IStudentService studentService = new StudentService();
        IUserService userService = new UserService();
        public void StartApp()
        {
            Console.WriteLine("Welcome to stud reg app \n1. register \n2. login \n3. logout");
            string response = Console.ReadLine()!;

            if (response == "1")
            {

            }
            else if (response == "2")
            {

            }
            else if (response == "3")
            {

            }
            else
            {

            }

        }

        public void Register()
        {
            Console.Write("enter your name : ");
            string name = Console.ReadLine()!;

            Console.Write("enter your Email : ");
            string email = Console.ReadLine()!;
            Console.Write("enter your AdminNum : ");
            string adminNumber = Console.ReadLine()!;
            Console.Write("enter your Address : ");
            string address = Console.ReadLine()!;

            Console.Write("enter your password : ");
            string password = Console.ReadLine()!;
            Student response = studentService.CreateStudent(name, email, adminNumber, address, password);
            if (response == null)
            {
                Console.Write("registration fail ");

            }
            else
            {
                Console.Write("registration sucessful");

            }
        }

        public void Login()
        {
            Console.Write("enter your Email : ");
            string email = Console.ReadLine()!;
            Console.Write("enter your AdminNum : ");
            string password = Console.ReadLine()!;

            var response = userService.Login(email, password);
            if (response == null)

            {
                Console.Write("login fail ");
            }
            else
            {
                Console.Write("login sucessful");
            }

        }

    }
}