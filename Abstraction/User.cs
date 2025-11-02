using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    public class User : Account, IPerson
    {
        private static int idCount = 0;
        public int Id { get;}
        public string Fulname { get; set; }
        public string Email { get; set; }
        private string password;
        public string Password
        {
            get { return password; }
            set
            {
                if (PasswordChecker(value))
                    password = value;
                else
                    Console.WriteLine("Sifre sertleri odemir");
            }
        }

        public User(string fulname, string email, string password)
        {
            Id = idCount++;
            Fulname = fulname;
            Email = email;
            Password = password;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id} , Fullname: {Fulname}, Email: {Email}");
        }

        
    }
}
