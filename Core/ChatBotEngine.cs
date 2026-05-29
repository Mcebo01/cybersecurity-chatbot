using System;
using System.Collections.Generic;
using System.Linq;

namespace GUIapp.Classes
{
    public class ChatBotEngine
    {
        private List<string> reply;
        private List<string> ignore;

        public string CurrentTopic { get; private set; } = "";

        public ChatBotEngine(List<string> reply, List<string> ignore)
        {
            this.reply = reply;
            this.ignore = ignore;
        }

        public string GetResponse(string questions)
        {
            string[] words = questions.Split(
                new char[] { ' ', ',', '.', '?', '!', ';', ':' },
                StringSplitOptions.RemoveEmptyEntries);

            bool found = false;

            Random rand = new Random();

            List<string> answersFound = new List<string>();

            foreach (string word in words)
            {
                if (word.Length < 3 || ignore.Contains(word))
                    continue;

                var matches = reply
                    .Where(r => r.ToLower().Contains(word))
                    .ToList();

                if (matches.Count > 0)
                {
                    found = true;

                    CurrentTopic = word;

                    answersFound.Add(matches[rand.Next(matches.Count)]);
                }
            }

            // follow-up logic
            if (!found && !string.IsNullOrEmpty(CurrentTopic))
            {
                if (questions.Contains("another") ||
                    questions.Contains("more") ||
                    questions.Contains("explain"))
                {
                    var related = reply
                        .Where(r => r.ToLower().Contains(CurrentTopic))
                        .ToList();

                    if (related.Count > 0)
                    {
                        answersFound.Add(
                            related[rand.Next(related.Count)]);

                        found = true;
                    }
                }
            }

            if (found)
                return string.Join("\n", answersFound);

            return "";
        }
    }
}