using System;

namespace GUIapp.Classes
{
    public class PersonalizationManager
    {
        public string FavouriteTopic { get; set; } = "";

        public string GetPersonalizedResponse()
        {
            if (string.IsNullOrEmpty(FavouriteTopic))
                return "";

            string[] prefixes =
            {
                $"Since you're interested in {FavouriteTopic}, ",
                $"Building on your interest in {FavouriteTopic}, "
            };

            string prefix =
                prefixes[new Random().Next(prefixes.Length)];

            return prefix + GetTip(FavouriteTopic);
        }

        private string GetTip(string topic)
        {
            switch (topic.ToLower())
            {
                case "password":
                    return "use strong passwords.";

                case "privacy":
                    return "review privacy settings regularly.";

                default:
                    return "stay safe online.";
            }
        }
    }
}