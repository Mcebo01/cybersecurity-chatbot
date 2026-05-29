using demo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GUIapp
{
    public partial class MainWindow : Window
    {
        // Generic Collections (Rubric requirement)
        private List<string> reply = new List<string>();
        private List<string> ignore = new List<string>();
        private user_name check_name = new user_name();

        // Variables
        private string username = string.Empty;
        private string favouriteTopic = string.Empty;        // Memory & Recall
        private string currentTopic = string.Empty;          // Conversation Flow
        private int counting = 0;

        // Delegate
        private delegate void ResponseHandler(string message);
        private ResponseHandler dynamicResponse;

        public MainWindow()
        {
            InitializeComponent();

            // Initialize responses
            new respond(reply, ignore);

            // Voice greeting (Added voice greeting functionality)
            voice_greeting greet = new voice_greeting();
            greet.greet();

            // Setup delegate
            dynamicResponse = HandleDynamicResponse;
        }

        private void proceed(object sender, RoutedEventArgs e)
        {
            home_grid.Visibility = Visibility.Hidden;
            username_grid.Visibility = Visibility.Visible;
        }

        private void submit_name(object sender, RoutedEventArgs e)
        {
            username = check_name.submit_name(usernames_input, chats);

            // Validate username
            if (string.IsNullOrWhiteSpace(username))
            {
                return; // Stay on username screen
            }

            LoadUserMemory();

            username_grid.Visibility = Visibility.Hidden;
            chat_grid.Visibility = Visibility.Visible;

            error_method("ChatBot", $"Hello {username}! How can I help you stay safe online today?");
        }
        private void send(object sender, RoutedEventArgs e)
        {
            string rawQuestion = question.Text.Trim();

            if (string.IsNullOrWhiteSpace(rawQuestion))
            {
                error_method("ChatBot", "Please enter a message.");
                return;
            }

            // Display user message
            error_method(username, rawQuestion);
            question.Clear();

            string cleaned = RemoveSpecialCharacters(rawQuestion.ToLower());
            auto_show_interest();
            ai_check(cleaned);
        }

        private void ai_check(string questions)
        {
            if (string.IsNullOrWhiteSpace(questions)) return;

            string[] words = questions.Split(new char[] { ' ', ',', '.', '?', '!', ';', ':' },
                                           StringSplitOptions.RemoveEmptyEntries);

            bool found = false;
            string message = "";
            Random rand = new Random();
            List<string> answers_found = new List<string>();

            foreach (string word in words)
            {
                if (word.Length < 3 || ignore.Contains(word)) continue;

                // === INTEREST MEMORY ===
                if (questions.Contains("interested"))
                {
                    HandleInterestMemory(questions);
                }

                // ==== SENTIMENT DETECTION ====
                if (ContainsSentiment(word))
                {
                    message += GetSentimentResponse(word) + " ";
                }

                // ==== KEYWORD RECOGNITION ====
                var matches = reply.Where(r => r.ToLower().Contains(word)).ToList();
                if (matches.Count > 0)
                {
                    found = true;
                    currentTopic = word;
                    answers_found.Add(matches[rand.Next(matches.Count)]);
                }
            }

            // ==== CONVERSATION FLOW (Follow-ups) ====
            if (!found && !string.IsNullOrEmpty(currentTopic))
            {
                if (questions.Contains("another") || questions.Contains("more") ||
                    questions.Contains("explain") || questions.Contains("tell me"))
                {
                    var related = reply.Where(r => r.ToLower().Contains(currentTopic)).ToList();
                    if (related.Count > 0)
                    {
                        answers_found.Add(related[rand.Next(related.Count)]);
                        found = true;
                    }
                }
            }

            // show response
            if (found || !string.IsNullOrEmpty(message))
            {
                string finalMessage = message + string.Join("\n", answers_found);
                error_method("ChatBot", finalMessage.Trim());
            }
            else
            {
                string[] fallbacks =
                {
                    "I'm not sure I understand. Could you rephrase?",
                    "Try asking about passwords, phishing, privacy, or scams.",
                    "I didn't catch that. What cybersecurity topic would you like to explore?"
                };
                error_method("ChatBot", fallbacks[rand.Next(fallbacks.Length)]);
            }
        }

        // ==================== MEMORY & RECALL ====================
        private void HandleInterestMemory(string input)
        {
            string lower = input.ToLower();
            string topic = "";

            int idx = lower.IndexOf("interested in");
            if (idx >= 0)
            {
                idx += 14;
                string rest = lower.Substring(idx).Trim();
                topic = rest.Split(new char[] { ' ', ',', '.' })[0];
            }

            if (!string.IsNullOrEmpty(topic) && topic.Length > 2)
            {
                favouriteTopic = topic;
                SaveToMemoryFile();

                error_method("ChatBot", $"Great, {username}! I'll remember you're interested in **{topic}**.");
            }
        }

        private void SaveToMemoryFile()
        {
            try
            {
                string filename = "user_memory.txt";
                var lines = File.Exists(filename) ? File.ReadAllLines(filename).ToList() : new List<string>();

                bool updated = false;
                for (int i = 0; i < lines.Count; i++)
                {
                    if (lines[i].StartsWith($"{username}:"))
                    {
                        lines[i] = $"{username}: favouriteTopic={favouriteTopic}";
                        updated = true;
                        break;
                    }
                }

                if (!updated)
                    lines.Add($"{username}: favouriteTopic={favouriteTopic}");

                File.WriteAllLines(filename, lines);
            }
            catch { }
        }

        private void LoadUserMemory()
        {
            try
            {
                string filename = "user_memory.txt";
                if (!File.Exists(filename)) return;

                var lines = File.ReadAllLines(filename);
                foreach (var line in lines)
                {
                    if (line.StartsWith($"{username}:"))
                    {
                        var parts = line.Split('=');
                        if (parts.Length > 1)
                            favouriteTopic = parts[1].Trim();
                        break;
                    }
                }
            }
            catch { }
        }

        private void PersonalizeResponse()
        {
            if (string.IsNullOrEmpty(favouriteTopic)) return;

            string[] prefixes =
            {
                $"Since you're interested in {favouriteTopic}, ",
                $"Building on your interest in {favouriteTopic}, ",
                $"As someone who cares about {favouriteTopic}, "
            };

            string prefix = prefixes[new Random().Next(prefixes.Length)];
            string tip = GetRandomTipForTopic(favouriteTopic);

            error_method("ChatBot", prefix + tip);
        }

        private string GetRandomTipForTopic(string topic)
        {
            switch (topic.ToLower())
            {
                case "password":
                case "passwords":
                    return "use strong unique passwords and a password manager.";
                case "privacy":
                    return "regularly review your privacy settings on social media and apps.";
                case "phishing":
                case "scam":
                    return "always verify the sender and never click suspicious links.";
                default:
                    return "keep your software updated and stay vigilant online.";
            }
        }

        // ===================== SENTIMENT =====================
        private bool ContainsSentiment(string word)
        {
            return word.Contains("worried") || word.Contains("frustrated") ||
                   word.Contains("confused") || word.Contains("scared") ||
                   word.Contains("angry") || word.Contains("curious");
        }

        private string GetSentimentResponse(string sentiment)
        {
            var responses = new Dictionary<string, string[]>
            {
                {"worried", new[] {"I understand you're worried. Let's keep you safe. ", "It's normal to feel concerned about online threats. "}},
                {"frustrated", new[] {"I see you're frustrated. Let's work through this. ", "Take a deep breath, I'm here to help. "}},
                {"confused", new[] {"No problem! Let me explain it clearly. "}},
            };

            foreach (var kvp in responses)
                if (sentiment.Contains(kvp.Key))
                    return kvp.Value[new Random().Next(kvp.Value.Length)];

            return "I understand how you feel. ";
        }

        // ===================== AUTO RECALL =====================
        private void auto_show_interest()
        {
            counting++;
            if (counting >= 3)
            {
                PersonalizeResponse();
                counting = 0;
            }
        }

        private string RemoveSpecialCharacters(string input)
        {
            return Regex.Replace(input, @"[^a-zA-Z0-9\s]", " ").Trim();
        }

        // ===================== UI MESSAGE =====================
        private void error_method(string name, string message)
        {
            Border border = new Border
            {
                Margin = new Thickness(8, 6, 8, 6),
                Padding = new Thickness(12),
                CornerRadius = new CornerRadius(12),
                Background = name.ToLower().Contains("chatbot")
                    ? new SolidColorBrush(Color.FromRgb(220, 240, 255))
                    : new SolidColorBrush(Color.FromRgb(245, 245, 245)),
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1)
            };

            TextBlock tb = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 14 };

            tb.Inlines.Add(new System.Windows.Documents.Run($"{name}: ")
            {
                FontWeight = FontWeights.Bold,
                Foreground = name.ToLower().Contains("chatbot") ? Brushes.DarkBlue : Brushes.DarkGreen
            });
            tb.Inlines.Add(new System.Windows.Documents.Run(message));

            border.Child = tb;
            chats.Items.Add(border);
            chats.ScrollIntoView(chats.Items[chats.Items.Count - 1]);
        }

        private void HandleDynamicResponse(string message)
        {
            error_method("ChatBot", message);
        }
    }
}
