using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GUIapp.Classes
{
    public class MemoryManager
    {
        private readonly string filename = "user_memory.txt";

        public void SaveMemory(string username, string favouriteTopic)
        {
            try
            {
                var lines = File.Exists(filename)
                    ? File.ReadAllLines(filename).ToList()
                    : new List<string>();

                bool updated = false;

                for (int i = 0; i < lines.Count; i++)
                {
                    if (lines[i].StartsWith($"{username}:"))
                    {
                        lines[i] =
                            $"{username}: favouriteTopic={favouriteTopic}";

                        updated = true;

                        break;
                    }
                }

                if (!updated)
                {
                    lines.Add(
                        $"{username}: favouriteTopic={favouriteTopic}");
                }

                File.WriteAllLines(filename, lines);
            }
            catch { }
        }

        public string LoadMemory(string username)
        {
            try
            {
                if (!File.Exists(filename))
                    return "";

                var lines = File.ReadAllLines(filename);

                foreach (var line in lines)
                {
                    if (line.StartsWith($"{username}:"))
                    {
                        var parts = line.Split('=');

                        if (parts.Length > 1)
                            return parts[1].Trim();
                    }
                }
            }
            catch { }

            return "";
        }
    }
}