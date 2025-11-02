using System;
using System.Numerics;
using System.Text;

namespace HauntedMansion
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "🎃 Haunted Mansion: The Curse of the Pumpkin 🎃";
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("👋 Xos geldin, cesur maceraci!");
            Console.Write("🧛 Adini daxil et: ");
            string name = Console.ReadLine();

            var player = new Player(name);
            var engine = new GameEngine(player);
            engine.Start();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n🕷️ Oyun bitdi. Yeniden oynamag ucun Enter bas.");
            Console.ResetColor();
            Console.ReadLine();
        }
    }
}
