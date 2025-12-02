using System;
using System.Text;

namespace Lesson3_ControlFlow
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("🚀 Урок 3: Управление потоком выполнения");
            Console.WriteLine("Начинаем с if/else...");

            decimal currentPrice = 1.08450m;
            decimal support = 1.08000m;
            decimal resistance = 1.09000m;

            // Правильная логика: if → else if → else (без ; после })
            if (currentPrice > resistance)
            {
                Console.WriteLine("⚠️ Цена выше сопротивления!");
            }
            else if (currentPrice < support)
            {
                Console.WriteLine("⚠️ Цена ниже поддержки!");
            }
            else
            {
                Console.WriteLine("📊 Цена в диапазоне");
            }

            Console.Write("\nВведите текущую цену: ");
            string input = Console.ReadLine();
            if (decimal.TryParse(input, out decimal userPrice))
            {
                if (userPrice > resistance)
                {
                    Console.WriteLine("⚠️ Цена выше сопротивления!");
                }
                else if (userPrice < support)
                {
                    Console.WriteLine("⚠️ Цена ниже поддержки!");
                }
                else
                {
                    Console.WriteLine("📊 Цена в диапазоне");
                }
            }
            else
            {
                Console.WriteLine("❌ Неверный формат цены.");
            }
        }
    }
}