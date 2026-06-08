using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurity_Awareness_Assistant
{
    internal class BotAsciiArt
    {
        //---------------------------------------------------------------------------------------------------------
        //ASCII art for the chatbot, a simple representation of a robot to give the chatbot a visual identity
        

        public void Bot()
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine(@"
        ____
 _(\    |@@|
(__/\__ \--/ __
   \___|----|  |   __
       \ }{ /\ )_ / _\
       /\__/\ \__O (__
      (--/\--)    \__/
      _)(  )(_
     `---''---`
        ");
            Console.ResetColor();
        }
    }
}
       
    
