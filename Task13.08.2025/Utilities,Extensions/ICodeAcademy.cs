using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task13._08._2025.Models;

namespace Task13._08._2025.Utilities_Extensions
{
    internal interface ICodeAcademy
    {
        string CodeEmail {  get; set; }
        void GenerateEmail();
    }
}
