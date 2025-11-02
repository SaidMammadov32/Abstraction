using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    public class Group
    {
        public string GroupNo { get; set; }
        public int StudentLimit { get; set; }
        private Student[] students;

        public Group(string groupNo, int studentLimit)
        {
            while (!CheckGroupNo(groupNo))
            {
                Console.WriteLine("Group No sertleri odemir");
                groupNo = Console.ReadLine();
            }

            while (studentLimit < 5 || studentLimit > 18)
            {
                Console.WriteLine("Student limit 5 ile 18 arasinda olmalidir.");
                int.TryParse(Console.ReadLine(), out studentLimit);
            }

            GroupNo = groupNo;
            StudentLimit = studentLimit;
            students = new Student[0];
        }



        public bool CheckGroupNo(string groupNo)
        {
            if(!string.IsNullOrWhiteSpace(groupNo) && groupNo.Length <= 4)
            {
                return false;
            }
            string herf = groupNo.Substring(0, 2);
            string reqem = groupNo.Substring(2, 2);

            return herf.All(char.IsUpper) && reqem.All(char.IsDigit);
        }

        public void AddStudent(Student student)
        {
            if (students == null)
            {
                Console.WriteLine("Qrup duzgun yaradilmadi!");
                return;
            }

            if (students.Length >= StudentLimit)
            {
                Console.WriteLine("Limit dolub");
                return;
            }

            Array.Resize(ref students, students.Length + 1);
            students[^1] = student;
            Console.WriteLine($"{student.Fullname} qrupa elave edildi");
        }

        public Student GetStudent(int id)
        {
            foreach(var student in students)
            {
                if(student.Id == id)
                {
                    return student;
                }

            }
            return null;
        }

        public Student[] GetAllStudents()
        {
            return students;
        }
    }
}
