using Abstraction;

Console.WriteLine("User yarat:");

Console.Write("Fullname: ");
string fullname = Console.ReadLine();

Console.Write("Email: ");
string email = Console.ReadLine();

string password;
while (true)
{
Console.WriteLine("Password daxil edin:");
password = Console.ReadLine();

if (Account.PasswordChecker(password))
break;
else
Console.WriteLine("Sifre sertleri odemir");
}

User user = new User(fullname, email, password);


MAINMENU:
Console.WriteLine("Menu");
Console.WriteLine("1. Show info");
Console.WriteLine("2. Create new group");
Console.WriteLine("0. Exit");
Console.Write("secimi daxil et: ");
string choice = Console.ReadLine();

switch (choice)
{
    case "1":
        user.ShowInfo();
        goto MAINMENU;
    case "2":
        Console.Write("GroupNo: ");
        string groupNo = Console.ReadLine();

        Console.Write("Student limit: ");
        int.TryParse(Console.ReadLine(), out int studentLimit);

        Group group = new Group(groupNo, studentLimit);
        Console.WriteLine($"Qrup {group.GroupNo} yaradıldı.");


    GROUPMENU:
        Console.WriteLine("GRUP MENU");
        Console.WriteLine("1. Show all students");
        Console.WriteLine("2. Get student by id");
        Console.WriteLine("3. Add student");
        Console.WriteLine("0. Back to main menu");
        Console.Write("secimi daxil et: ");
        string groupChoice = Console.ReadLine();

        switch (groupChoice)
        {
            case "1":
                var students = group.GetAllStudents();
                if (students.Length == 0)
                {
                    Console.WriteLine("Grupda telebe yoxdur");
                }
                else
                {
                    foreach (var st in students)
                        st.ShowInfo();
                }
                goto GROUPMENU;

            case "2":
                Console.Write("Student ID: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    var studentt = group.GetStudent(id);
                    if (studentt != null)
                        studentt.ShowInfo();
                    else
                        Console.WriteLine("Bu ID-li student yoxdur");
                }
                else
                {
                    Console.WriteLine("Yanlis ID daxil edilib");
                }
                goto GROUPMENU;

            case "3":
                Console.Write("Fullname: ");
                string stName = Console.ReadLine();

                Console.Write("Point: ");
                if (!double.TryParse(Console.ReadLine(), out double point))
                {
                    Console.WriteLine("Point eded olmalidir");
                    goto GROUPMENU;
                }

                if (string.IsNullOrWhiteSpace(stName))
                {
                    Console.WriteLine("Fullname bos ola bilmez.");
                    goto GROUPMENU;
                }

                Student student = new Student(stName, point);
                group.AddStudent(student);
                goto GROUPMENU;

            case "0":
                Console.WriteLine("Esas menyuya qayidir...");
                goto MAINMENU;

            default:
                Console.WriteLine("Yanlis secim.");
                goto GROUPMENU;
        }

    case "0":
        Console.WriteLine("Proqram bitdi.");
        break;

    default:
        Console.WriteLine("Yanlis secim. Yeniden cehd edin.");
        goto MAINMENU;
}