using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace practica11
{
    internal class Player
    {
        private int level;
        private int health;

        public int Level
        {
            get { return level; }
            set
            {
                if (value < 1 || value > 100)
                {
                    Console.WriteLine("Уровень должен быть от 1 до 100");
                }
                else
                {
                    level = value;
                }
            }
        }
        public int Health
        {
            get { return health; }
            set
            {
                if (value < 0 || value > 100)
                {
                    Console.WriteLine("Здоровье должно быть от 0 до 100");
                }
                else
                {
                    health = value;
                }
            }
        }
        public string Name { get; init; }

        public bool IsAlive
        {
            get { return Health > 0; }
        }

        public Player(string name, int level, int health)
        {
            Name = name;
            Level = level;
            Health = health;
        }

        public void TakeDamage(int damage)
        {
            if (Health > 0)
            {
                Health -= damage;
                Console.WriteLine($"Игрок: {Name}, уровень: {Level}, здоровье: {Health}, жив: {(IsAlive ? "да" : "нет")}");
            }
        }

    }
}
