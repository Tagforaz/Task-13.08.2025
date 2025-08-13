using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Task13._08._2025.Models;
using Task13._08._2025.Utilities_Extensions;

namespace Task13._08._2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                string name;
                string surname;
                while (true)
                {
                    Console.WriteLine("Name: ");
                    name = Console.ReadLine();
                    if (name.CheckName())
                    break;
                    Console.WriteLine("Name was wrong format.Input again");
                }
                while (true)
                {
                    Console.WriteLine("Surname: ");
                    surname = Console.ReadLine();
                    if (surname.CheckName())
                    break;
                    Console.WriteLine("Surname was wrong format.Input again");
                }
                Student student = new Student(name, surname);
                student.GetInfo();
                Console.WriteLine("If you wanna stop?y/n");
                string answer = Console.ReadLine();
                if (answer != "n")
                    break;
            }
        }
    }
}
