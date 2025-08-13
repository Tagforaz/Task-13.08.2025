
using Task13._08._2025.Utilities_Extensions;

namespace Task13._08._2025.Models
{
    internal class Student:ICodeAcademy
    {
        public static int s_count;
        public int Id { get; set; }
        string _name;
        string _surname;
       
        public string Name //nedense string in birinci herfi boyuk dusmusdu duzeltdim))
        { get
            {
                return _name;
            }
            set
            {
                if (!value.CheckName())
                    return;
                _name = value.Capitalize();
            }
        }
        public string Surname //nedense string in birinci herfi boyuk dusmusdu duzeltdim))
        {
            get
            {
                return _surname;
            }
            set
            {
                if (!value.CheckName())  
                    return;
                _surname = value.Capitalize();
            }
        }
        public string CodeEmail { get; set; }
        public Student(string name,string surname)
        {
            s_count++;
            Id = s_count;
            Name = Name; //Bu menasiz bir setir olub sonradan deyisiklik etmisem silmek yadimdan cixib
            Surname = surname;
            Name = name;
            GenerateEmail();
        }
        public void GenerateEmail()
        {
            CodeEmail = $"{Name.ToLower()}.{Surname.ToLower()}{Id}@code.edu.az";
        }
        public void GetInfo()
        {
            Console.WriteLine($"Id: {Id},Name: {Name}, Surname: {Surname}, Email: {CodeEmail}");
        }
    }
}
