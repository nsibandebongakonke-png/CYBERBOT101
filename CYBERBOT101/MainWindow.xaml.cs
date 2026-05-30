using System.Collections.Generic;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace CHATBOT
{
    public partial class MainWindow : Window
    {
        private int index = 0;
        private List<string> tips = new List<string>()
        {
            "Strong passwords: Use strong passwords with letters, numbers, and symbols.",
            "Password protection: Passwords protect your accounts. Weak passwords can be easily hacked.",
            "Phishing awareness: Phishing is when attackers trick you into giving personal info (via fake emails or messages).",
            "Spotting phishing: Phishing is a scam where fake emails or messages trick you into revealing personal information.",
            "Online safety purpose: The bot's purpose is to help you stay safe online.",
            "General tip: Avoid using the same password for multiple accounts."
        };

        public MainWindow()
        {
            InitializeComponent();

            // Play greeting sound (safe)
            try
            {
                SoundPlayer player = new SoundPlayer("Greeting.wav");
                player.Play();
            }
            catch { }

            // Add welcome message
            AddChatMessage("Cyberbot", "Welcome to the Cyberbot R Chatbot!", Colors.Green);
        }

        private void sendbtn_Click(object sender, RoutedEventArgs e)
        {
            string userMessage = textspace.Text.Trim();
            if (string.IsNullOrEmpty(userMessage))
                return;

            // Show user's message
            AddChatMessage("You", userMessage, Colors.Blue);

            // Show bot's cybersecurity tip
            if (index < tips.Count)
            {
                AddChatMessage("Cyberbot", tips[index], Colors.Green);
                index++;
            }
            else
            {
                AddChatMessage("Cyberbot", "That's all my tips for now! Stay safe online.", Colors.Green);
            }

            // Clear input and auto-scroll
            textspace.Clear();
            chatScrollViewer.ScrollToBottom();
        }

        private void AddChatMessage(string sender, string message, Color color)
        {
            TextBlock textBlock = new TextBlock
            {
                Text = $"{sender}: {message}",
                FontSize = 20,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(5, 2, 5, 2),
                Foreground = new SolidColorBrush(color)
            };
            ChatStackPanel.Children.Add(textBlock);
        }

    }
}