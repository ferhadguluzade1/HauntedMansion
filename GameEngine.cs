using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace HauntedMansion
{
    public class GameEngine
    {
        private Player player;
        private List<Room> rooms;
        private Random random = new Random();

        public GameEngine(Player player)
        {
            Console.OutputEncoding = Encoding.UTF8;
            this.player = player;
            rooms = new List<Room>
            {
                new Room(RoomType.Kitchen, new Event(EventType.Bad, "Soyuducudan qara qaz cixdi!", 15)),
                new Room(RoomType.Library, new Event(EventType.Puzzle, "Kohne kitab oz-ozune acildi!", 0)),
                new Room(RoomType.Basement, new Event(EventType.Bad, "Zincir sesi ve qorxulu gulus esidildi!", 20)),
                new Room(RoomType.Hallway, new Event(EventType.Neutral, "Kulek otagin qapilarini ciqqildatdi...", 0)),
                new Room(RoomType.Garden, new Event(EventType.Good, "Qorxulu balqabaq seninle dost oldu 🎃", 25, true)),
                new Room(RoomType.Chapel, new Event(EventType.Good, "Bir dua oxudun, ruhlar sene toxunmadi.", 30))
            };
        }

        public void Start()
        {
            ShowIntro();

            while (player.IsAlive && player.Keys < 3)
            {
                var currentRoom = rooms[random.Next(rooms.Count)];
                currentRoom.Enter(player);
                player.ShowStatus();

                if (player.Keys >= 3 || !player.IsAlive) break;
                Thread.Sleep(1000);

                if (!AskContinue()) break;
                TransitionEffect();
            }

            ShowOutro();
        }

        private bool AskContinue()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write("\n🦇 Davam et (beli/xeyr): ");
            string answer = Console.ReadLine()?.ToLower();
            Console.ResetColor();
            return answer == "beli";
        }

        private void ShowIntro()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Clear();
            var intro = new[]
            {
                "🕸️ Xos geldin Haunted Mansion-a...",
                "👁️ Ruhlar seni izleyir...",
                "🎃 Her otada ya sans, ya lenet gizlenir...",
                "🌑 Seher acilmadan Golden Pumpkin-i tapmalisan!"
            };

            foreach (var line in intro)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine(line);
                Thread.Sleep(900);
            }
            Console.ResetColor();
        }

        private void TransitionEffect()
        {
            Console.Clear();
            var colors = new[] { ConsoleColor.DarkRed, ConsoleColor.DarkMagenta, ConsoleColor.DarkGray };
            foreach (var color in colors)
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.ForegroundColor = color;
                Console.WriteLine("🌫️ ...Mist surrounds you...");
                Thread.Sleep(250);
                Console.Clear();
            }
            Console.ResetColor();
        }

        private void ShowOutro()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n💀 Oyun bitdi...");
            Thread.Sleep(800);
            Console.WriteLine($"🎃 {player.Name}, sen {player.Score} xal topladin!");

            if (player.Keys >= 3)
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("🌕 Tebrikler! Golden Pumpkin seni qutardi!");
            }
            else if (!player.IsAlive)
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("👻 Ruhlar seni ebedi olaraq tutdu...");
            }
            else
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("🌫️ Ev hele de sirrini qoruyur...");
            }

            Console.ResetColor();
        }
    }
}

