using System.Text.RegularExpressions;

namespace staticstruct
{
    public static class Extension
    {
        public static bool Match(this string str, string pattern)
        {
            return Regex.IsMatch(str, pattern);
           
        }
          
    }
    
}

