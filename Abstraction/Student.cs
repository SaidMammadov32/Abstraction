using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    public class Student : IPerson
    {
        private static int idCount = 0;
        public int Id { get;}
        public string Fullname { get; set; }
        public double Point { get; set; }

        public Student(string fullname, double point)
        {
            while (string.IsNullOrWhiteSpace(fullname))
            {
                Console.WriteLine("Fullname bos ola bilmez. Yeniden daxil et:");
                fullname = Console.ReadLine();
            }

            while (point < 0)
            {
                Console.WriteLine("Point menfi ola bilmez. Yeniden daxil et:");
                double.TryParse(Console.ReadLine(), out point);
            }

            Id = idCount++;
            Fullname = fullname;
            Point = point;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}, Fullname: {Fullname}, Point: {Point}");
        }
    }
}
