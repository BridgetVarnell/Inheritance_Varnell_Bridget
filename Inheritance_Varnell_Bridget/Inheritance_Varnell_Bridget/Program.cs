using System;

namespace Inheritance_Varnell_Bridget
{
    class Program
    {
        static void Main(string[] args)
        {
            FPS myFPS = new FPS("M", "Red Dead Redemption 2");

            Console.WriteLine(myFPS.Describe());
            myFPS.PlayGame();

            FPS csGo = new FPS("M", "CS:GO");
            Console.WriteLine(csGo.Describe());
            csGo.PlayGame();
        }
    }
}