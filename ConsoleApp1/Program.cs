using System;

namespace CyberBotApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Play voice greeting
            AudioPlayer.PlayGreeting();

            // Show ASCII logo
            UIHelper.DisplayLogo();

            // Start chatbot
            Chatbot bot = new Chatbot();
            bot.StartChat();
        }
    }
}