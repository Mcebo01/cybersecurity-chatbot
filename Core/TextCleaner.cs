using System.Text.RegularExpressions;

namespace demo.Core
{
    public static class TextCleaner
    {
        public static string Clean(string input)
        {
            return Regex.Replace(
                input,
                @"[^a-zA-Z0-9\s]",
                " ").Trim();
        }
    }
}