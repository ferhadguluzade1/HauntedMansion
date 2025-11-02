using System;
using System.Text;

namespace HauntedMansion
{
    public class Player
    {

        public string Name { get; }
        public int Health { get; private set; }
        public int Fear { get; private set; }
        public int Keys { get; private set; }
        public int Score { get; private set; }

        public Player(string name)
        {
            Name = name;
            Health = 100;
            Fear = 0;
            Keys = 0;
            Score = 0;
        }

        public void AddScore(int points) => Score += points;
        public void AddKey() => Keys++;

        public void LoseHealth(int amount)
        {
            Health -= amount;
            if (Health < 0) Health = 0;
        }

        public void IncreaseFear(int amount)
        {
            Fear += amount;
            if (Fear > 100) Fear = 100;
        }

        public void ShowStatus()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n🎃 Oyuncu: {Name} | ❤️ Saglamliq: {Health} | 😱 Qorxu: {Fear}% | 🗝️ Acarlar: {Keys} | 💀 Xal: {Score}");
            Console.ResetColor();
        }

        public bool IsAlive => Health > 0 && Fear < 100;
    }
}

