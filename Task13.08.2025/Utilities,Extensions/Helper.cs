using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task13._08._2025.Utilities_Extensions
{
    internal static class Helper
    {
        public static string Capitalize(this string value)
        {
            return value.Substring(0, 1).ToUpper() + value.Substring(1).ToLower();
        }
        public static bool CheckName(this string name)
        {
            if (string.IsNullOrWhiteSpace(name))  
                return false;
            if (name.Length < 3 || name.Length > 25)
                return false;
            char c = name[0];
            for (int i = 1; i < name.Length; i++)
            {
                if (!char.IsLetter(c))
                    return false;
            }
            return true;
        }
    }
}
