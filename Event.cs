using System;
using System.Numerics;
using System.Text;
using System.Threading;

namespace HauntedMansion
{
    public class Event
    {
        public EventType Type { get; }
        public string Description { get; }
        public int Value { get; }
        public bool GivesKey { get; }

        public Event(EventType type, string description, int value, bool givesKey = false)
        {
            Type = type;
            Description = description;
            Value = value;
            GivesKey = givesKey;
        }

        public void Trigger(Player player)
        {
            Console.OutputEncoding = Encoding.UTF8;
            AnimateText($"\n👻 {Description}", ConsoleColor.Magenta, 30);

            switch (Type)
            {
                case EventType.Good:
                    player.AddScore(Value);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✨ {Value} xal qazandin!");
                    break;

                case EventType.Bad:
                    player.LoseHealth(Value);
                    player.IncreaseFear(10);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"💀 {Value} saglamliq itirdin!");
                    break;

                case EventType.Neutral:
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.WriteLine("🕸️ Hec ne bas vermedi, amma sanki kiminse gozleri seni izleyir...");
                    break;

                case EventType.Puzzle:
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("📜 Qarsisina bir tapmaca yazilib:");
                    Console.WriteLine("\"Meni gunduz itirirsen, gece tapirsan. Men kimem?\"");
                    Console.Write("👉 Cavab: ");
                    var answer = Console.ReadLine()?.Trim().ToLower();
                    if (answer == "goy" || answer == "sky")
                    {
                        Console.WriteLine("✅ Duz tapdin! +20 xal!");
                        player.AddScore(20);
                        player.AddKey();
                    }
                    else
                    {
                        Console.WriteLine("❌ Sehv! Ruhlar senin qorxunu artirdi...");
                        player.IncreaseFear(20);
                    }
                    break;
            }

            if (GivesKey)
            {
                player.AddKey();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("🗝️  Yeni bir acar tapdin!");
            }

            Console.ResetColor();
            Thread.Sleep(1000);
        }

        private void AnimateText(string text, ConsoleColor color, int delay)
        {
            Console.ForegroundColor = color;
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
            Console.ResetColor();
        }
    }
}