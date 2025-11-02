using System;
using System.Numerics;
using System.Text;
using System.Threading;

namespace HauntedMansion
{
    public class Room
    {
        public RoomType Type { get; }
        public Event RoomEvent { get; }

        public Room(RoomType type, Event roomEvent)
        {
            Type = type;
            RoomEvent = roomEvent;
        }

        public void Enter(Player player)
        {
            AnimateEntry(Type.ToString());
            RoomEvent.Trigger(player);
        }

        private void AnimateEntry(string roomName)
        {
            Console.OutputEncoding = Encoding.UTF8;
            var colors = new[] { ConsoleColor.DarkMagenta, ConsoleColor.DarkRed, ConsoleColor.DarkYellow };
            foreach (var color in colors)
            {
                Console.ForegroundColor = color;
                Console.WriteLine($"\n🌫️ {roomName} otagina daxil olursan...");
                Thread.Sleep(200);
                Console.Clear();
            }
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"\n🕯️ {roomName} otagina daxil oldun...");
            Thread.Sleep(400);
            Console.ResetColor();
        }
    }
}

