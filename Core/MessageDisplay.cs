using System.Windows.Controls;
using System.Windows.Media;
using System.Windows;

namespace GUIapp.Classes
{
    public class MessageDisplay
    {
        private ListBox chats;

        public MessageDisplay(ListBox chats)
        {
            this.chats = chats;
        }

        public void ShowMessage(string name, string message)
        {
            Border border = new Border
            {
                Margin = new Thickness(8),
                Padding = new Thickness(12),
                CornerRadius = new CornerRadius(12),

                Background = name.ToLower().Contains("chatbot")
                    ? new SolidColorBrush(Color.FromRgb(220, 240, 255))
                    : new SolidColorBrush(Color.FromRgb(245, 245, 245))
            };

            TextBlock tb = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                FontSize = 14
            };

            tb.Inlines.Add(
                new System.Windows.Documents.Run($"{name}: ")
                {
                    FontWeight = FontWeights.Bold
                });

            tb.Inlines.Add(
                new System.Windows.Documents.Run(message));

            border.Child = tb;

            chats.Items.Add(border);

            chats.ScrollIntoView(
                chats.Items[chats.Items.Count - 1]);
        }
    }
}