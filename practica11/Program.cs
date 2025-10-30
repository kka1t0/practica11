using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace practica11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--------- Задание 1 ---------");

            Car car = new Car("BMW", 150);
            car.Drive();

            Car car2 = new Car("BMW", -50);
            car2.Drive();

            Console.WriteLine();

            Console.WriteLine("--------- Задание 2 ---------");

            Phone phone = new Phone("Samsung", 80);
            phone.Use();
            phone.Use();
            phone.Use();

            Phone phone2 = new Phone("Samsung", 150);
            phone2.Use();

            Console.WriteLine();

            Console.WriteLine("--------- Задание 3 ---------");

            Book book1 = new Book("Война и мир");
            book1.Pages = 1200;
            book1.Info();

            Book book2 = new Book("Краткая история");
            book2.Info();

            Book book3 = new Book("");
            book3.Info();

            Console.WriteLine();

            Console.WriteLine("--------- Задание 4 ---------");

            Player player = new Player("Alex", 5, 70);
            Console.WriteLine($"Игрок: {player.Name}, уровень: {player.Level}, здоровье: {player.Health}, жив: {(player.IsAlive ? "да" : "нет")}");

            player.TakeDamage(30);
            player.TakeDamage(40);

            Player player2 = new Player("Alex", 0, 50);

            Console.WriteLine();

            Console.WriteLine("--------- Задание 5 ---------");

            Product product = new Product(1000, 20);
            product.Name = "Ноутбук";
            product.Show();

            product.Discount = 10;
            product.Show();

            product.Price = -100;
            product.Show();

            Console.WriteLine();

            Console.ReadKey();
        }
    }
}