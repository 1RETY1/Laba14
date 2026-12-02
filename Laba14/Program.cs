using System;

namespace Laba14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                ShowMenu();
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Ошибка: введите целое число.");
                    continue;
                }
                if (choice == 0)
                {
                    break;
                }
                Console.WriteLine();
                RunTask(choice);
                Console.WriteLine("\nНажмите любую клавишу, чтобы продолжить...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        private static void ShowMenu()
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №14");
            Console.WriteLine("ВЫБЕРИТЕ НОМЕР ЗАДАЧИ (0 - 2)");
            Console.WriteLine(" 0. Выход из программы");
            Console.WriteLine(" 1. Вариант 1: перечисление Color");
            Console.WriteLine(" 2. Вариант 2: перечисление Days");
            Console.Write("\nВаш выбор: ");
        }
        private static void RunTask(int choice)
        {
            switch (choice)
            {
                case 1:
                    RunColorTask();
                    break;
                case 2:
                    RunDaysTask();
                    break;
                default:
                    Console.WriteLine("Такой задачи нет в списке (от 1 до 2).");
                    break;
            }
        }
        // ВАРИАНТ 1: Название цвета по значению перечисления
        private static void RunColorTask()
        {
            Console.WriteLine("Вариант 1: Перечисление Color");
            if (!TryReadEnum("Введите номер цвета (1 - Red, 2 - Green, 3 - Blue): ", out Color color))
            {
                return;
            }
            PrintColorName(color);
            void PrintColorName(Color currentColor)
            {
                switch (currentColor)
                {
                    case Color.Red:
                        Console.WriteLine("Цвет: красный");
                        break;
                    case Color.Green:
                        Console.WriteLine("Цвет: зеленый");
                        break;
                    case Color.Blue:
                        Console.WriteLine("Цвет: синий");
                        break;
                }
            }
        }
        // ВАРИАНТ 2: Название дня недели по значению перечисления
        private static void RunDaysTask()
        {
            Console.WriteLine("Вариант 2: Перечисление Days");
            if (!TryReadEnum("Введите номер дня недели (1 - Monday ... 7 - Sunday): ", out Days day))
            {
                return;
            }
            PrintDayName(day);
            void PrintDayName(Days currentDay)
            {
                switch (currentDay)
                {
                    case Days.Monday:
                        Console.WriteLine("День недели: понедельник");
                        break;
                    case Days.Tuesday:
                        Console.WriteLine("День недели: вторник");
                        break;
                    case Days.Wednesday:
                        Console.WriteLine("День недели: среда");
                        break;
                    case Days.Thursday:
                        Console.WriteLine("День недели: четверг");
                        break;
                    case Days.Friday:
                        Console.WriteLine("День недели: пятница");
                        break;
                    case Days.Saturday:
                        Console.WriteLine("День недели: суббота");
                        break;
                    case Days.Sunday:
                        Console.WriteLine("День недели: воскресенье");
                        break;
                }
            }
        }
        private static bool TryReadEnum<T>(string message, out T value) where T : struct, Enum
        {
            Console.Write(message);
            value = default;
            if (!int.TryParse(Console.ReadLine(), out int number) || !Enum.IsDefined(typeof(T), number))
            {
                Console.WriteLine("Ошибка: такого значения нет в перечислении.");
                return false;
            }
            value = (T)(object)number;
            return true;
        }
    }
}