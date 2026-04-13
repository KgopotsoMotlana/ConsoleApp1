using System;

namespace CyberBotApp
{
    public class Chatbot
    {
        private string userName;

        public void StartChat()
        {
            Console.Write("\nEnter your name: ");
            userName = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(userName))
            {
                Console.Write("Name cannot be empty. Enter again: ");
                userName = Console.ReadLine();
            }

            UIHelper.TypingEffect($"\nHello {userName}! Welcome to the Cybersecurity Awareness Bot.");

            ChatLoop();
        }

        private void ChatLoop()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("\nYou: ");
                Console.ResetColor();

                string input = Console.ReadLine().ToLower();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Bot: Please enter something.");
                    continue;
                }

                if (input.Contains("exit"))
                {
                    Console.WriteLine("Bot: Goodbye! Stay safe online.");
                    break;
                }

                Respond(input);
            }
        }

        private void Respond(string input)
        {
            if (input.Contains("how are you"))
            {
                Console.WriteLine("Bot: I'm just code, but I'm here to help you stay safe!");
            }
            else if (input.Contains("purpose"))
            {
                Console.WriteLine("Bot: My purpose is to educate you about cybersecurity.");
            }
            else if (input.Contains("password"))
            {
                Console.WriteLine("Bot: Use strong, unique passwords and never share them.");
            }
            else if (input.Contains("phishing"))
            {
                Console.WriteLine("Bot: Be careful of fake emails asking for personal info.");
            }
            else if (input.Contains("safe browsing"))
            {
                Console.WriteLine("Bot: Always check URLs and avoid suspicious links.");
            }
            else
            {
                Console.WriteLine("Bot: I didn’t quite understand that. Could you rephrase?");
            }
        }
    }
}