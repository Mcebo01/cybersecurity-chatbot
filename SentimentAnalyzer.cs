using System;
using System.Collections.Generic;

namespace GUIapp.Classes
{
    public class SentimentAnalyzer
    {
        public bool ContainsSentiment(string word)
        {
            return word.Contains("worried") ||
                   word.Contains("frustrated") ||
                   word.Contains("confused") ||
                   word.Contains("scared");
        }

        public string GetSentimentResponse(string sentiment)
        {
            var responses = new Dictionary<string, string[]>
            {
                {
                    "worried",
                    new[]
                    {
                        "I understand you're worried."
                    }
                },

                {
                    "frustrated",
                    new[]
                    {
                        "I see you're frustrated."
                    }
                },

                {
                    "confused",
                    new[]
                    {
                        "Let me explain it clearly."
                    }
                }
            };

            foreach (var kvp in responses)
            {
                if (sentiment.Contains(kvp.Key))
                {
                    return kvp.Value[
                        new Random().Next(kvp.Value.Length)];
                }
            }

            return "";
        }
    }
}