using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurity_Awareness_Assistant
{
    internal class Greeting
    {
        public string userName = "";
        public void Main(string[] args)
        {
        //Chatbot greetings
            // The chatbot's name is displayed in green to differentiate it from the
            // user's input, enhancing readability and user experience.

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("CyberBot: ");
            Console.ResetColor();
            Console.WriteLine("Hi, I will be your personal cyber awareness assistant, your guide to staying safe online.");
            Console.WriteLine("What may I address you as?");
            Console.WriteLine();

            //Chatbot user input collection
            //The user's name is collected and stored in the userName variable,
            //which can be used throughout the chatbot's interactions to personalize responses and
            //create a more engaging experience for the user.

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("You: ");
            Console.ResetColor();
            string? nameInput = Console.ReadLine();

            //The Trim() method is used to remove any leading or trailing whitespace from the user's input,
            // ensuring that the name is stored in a clean format.

            userName = string.IsNullOrWhiteSpace(nameInput) ? "User" : nameInput.Trim();


            //If the user does not provide a name, default to "User"
            if (string.IsNullOrWhiteSpace(userName))
            {
                 userName = "User";
            }
            Console.WriteLine();

            //Chatbot response to user input
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("CyberBot: ");
            Console.ResetColor();
            Console.WriteLine($"Nice to meet you, {userName}. I'm here to help you navigate the world of cybersecurity. " +
                $"Feel free to ask me anything about online safety, best practices, or anything that concerns you.");
            Console.WriteLine($" Welcome, {userName}! Choose an option from the menu below.");
            Console.WriteLine();

        }
    }
}