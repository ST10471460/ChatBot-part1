// Dazhaun Thorne
// ST10471460
// Group 2
// PROG6221 - Assignment Part1
// This is a simple C# console application that serves as a starting point for the Cyber Security Awareness Assistant project.

//References :
//https://learn.microsoft.com/en-us/dotnet/api/system.media.soundplayer?view=windowsdesktop-10.0 {learing to add sound}
//https://www.delftstack.com/howto/csharp/csharp-play-sound/ {learin to add sound}
//https://stackoverflow.com/questions/22476492/call-a-method-from-another-class {help organise and restructure code}
//https://stackoverflow.com/questions/1060008/how-can-i-make-a-simple-console-menu-in-c {help with menu design}
//https://chatgpt.com/ {help with questions and replys on cybersecurity awareness topics}

//imports
using CyberSecurity_Awareness_Assistant;
using System;
using System.Collections.Generic;
using System.Media;
using System.Runtime.CompilerServices;
using System.IO;


internal static class Program
{
    //public string to store the user's name, which can be accessed across different classes
    public static string userName = "";

public static void Main(string[] args)
    {
        //calling the different classes to be used in the program
        ASCIIwallArtAnimation wall = new ASCIIwallArtAnimation();
        BotAsciiArt ascii = new BotAsciiArt();
        Greeting intro = new Greeting();
        DictionaryResponses response = new DictionaryResponses();
        MenueTopicsInterface menu = new MenueTopicsInterface();

        //using the different classes to display the ASCII art, greet the user, and show the menu options
        wall.ASCIIart();
        ascii.Bot();
        intro.Main(args);
        menu.PrintDivider();
        menu.PrintMenu();


        //main loop
        //the loop will continue to run until the user decides to exit the chatbot by typing "exit"
        bool running = true;
        while (running)
        {


        //choice prompt for the user to ask questions or exit the chatbot
        //rawChoice is used to store the user's input, which is then processed to determine the appropriate response or action
            string? rawChoice = Console.ReadLine();
            string choice = (rawChoice ?? string.Empty).Trim().ToLowerInvariant();
            Console.WriteLine();

            //switch statement to handle the user's choice and call the appropriate methods based on their input
            switch (choice)
            {
                //passwordinfo case will call the method that provides information
                //about creating strong passwords and password management
                case "1":
                    menu.PasswordInfo();
                    break;

                //phishinginfo case will call the method that provides information
                //about phishing attacks, how to recognize them, and how to protect against them
                case "2":
                    menu.PhishingInfo();
                    break;

                //browsinginfo case will call the method that provides information about safe
                //browsing practices, such as avoiding suspicious links and using secure connections
                case "3":
                    menu.BrowsingInfo();
                    break;

                //free text case will allow the user to ask any cybersecurity related question and the
                //chatbot will respond with a relevant answer based on the keywords in the user's input
                case "4":
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("CyberBot: ");
                    Console.ResetColor();

                    Console.WriteLine($"Sure thing, {userName}! " +
                        $"Ask me about passwords, phishing, links, VPNs, 2FA, safe browsing, or anything cyber-related.");
                    Console.WriteLine();
                    Console.Write($"{userName}: ");
                    
                    //userInput is used to store the user's free text input, which is then passed
                    //to the HandleFreeText method of the DictionaryResponses class to generate an
                    //appropriate response based on the keywords in the user's input

                    string? userInput = Console.ReadLine();

                    //the HandleFreeText method will analyze the user's input and provide a relevant
                    //response based on the keywords it detects

                    response.HandleFreeText(userInput ?? string.Empty);
                    break;

                // case to exit the chatbot
                // when the user types "exit", the chatbot will display a farewell message and set the running
                // variable to false, which will break the loop and end the program

                case "exit":
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("CyberBot: ");
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("It was great chatting with you, " + userName + "! Remember to stay vigilant" +
                        " and safe online.");
                    Console.ResetColor();

                    //setting running to false will break the loop and end the program
                    running = false;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("CyberBot: ");
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Goodbye!");
                    Console.ResetColor();
                    break;

                //case if the user asks a question out of scope of the chatbot's knowledge
                default:
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("CyberBot: ");
                    Console.ResetColor();
                    Console.WriteLine("I'm sorry, I did't catch that " +
                        "But I'm here to help with any cybersecurity related questions you may have.");
                    Console.WriteLine("Please enter a number between 1 - 4.");
                    Console.WriteLine("You could type exit to leave the program");
                    Console.WriteLine();
                    break;
            }

        }
    }
}