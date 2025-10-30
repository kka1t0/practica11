using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica11
{
    internal class Phone
    {
        private int battery;

        public int Battery
        {
            get { return battery; }
            set
            {
                if (value < 0 || value > 100)
                {
                    Console.WriteLine("Заряд батареи должен быть от 0 до 100");
                }
                else
                {
                    battery = value;
                }
            }
        }
        public string Brand { get; init; }

        public Phone(string brand, int battery)
        {
            Brand = brand;
            Battery = battery;
        }
        public void Use()
        {
            if (Battery > 10)
            {
                Battery -= 10;
            }
            Console.WriteLine($"{Brand}: заряд {Battery}%");
        }
    }
}