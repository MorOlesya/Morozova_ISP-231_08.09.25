using System;
using System.Runtime.InteropServices;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            //Задание 1
            Console.WriteLine("Задание 1");
            Console.Write("Введите число: ");
            int num_1 = int.Parse(Console.ReadLine());
            if (num_1 % 2 == 0)
            {
                Console.WriteLine($"Число {num_1} чётное");
            }
            else
            {
                Console.WriteLine($"Число {num_1} нечётное");
            }

            //Задание 2
            Console.WriteLine();
            Console.WriteLine("Задание 2");
            Console.Write("Введите пароль: ");
            string password1 = Console.ReadLine();
            Console.Write("Подтвердите пароль: ");
            string password2 = Console.ReadLine();
            if (password1 == password2)
            {
                Console.WriteLine("Пароль принят");
            }
            else
            {
                Console.WriteLine("Пароль не принят");
            }

            //Задание 3
            Console.WriteLine();
            Console.WriteLine("Задание 3");
            Console.Write("Введите четырехзначное число: ");
            int num_3 = int.Parse(Console.ReadLine());
            int num1_3 = num_3 / 1000;
            int num2_3 = num_3 / 100 % 10;
            int num3_3 = num_3 / 10 % 10;
            int num4_3 = num_3 % 10;
            if (num1_3 + num4_3 == num2_3 - num3_3)
            {
                Console.WriteLine("ДА");
            }
            else
            {
                Console.WriteLine("НЕТ");
            }

            //Задание 4
            Console.WriteLine();
            Console.WriteLine("Задание 4");
            Console.Write("Введите ваш возраст: ");
            int age = int.Parse(Console.ReadLine());
            if (age >= 18)
            {
                Console.WriteLine("Доступ разрешен");
            }
            else
            {
                Console.WriteLine("Доступ запрещен");
            }

            //Задание 5
            Console.WriteLine();
            Console.WriteLine("Задание 5");
            Console.Write("Введите число 1: ");
            int num1_5 = int.Parse(Console.ReadLine());
            Console.Write("Введите число 2: ");
            int num2_5 = int.Parse(Console.ReadLine());
            if (num1_5 > num2_5)
            {
                Console.WriteLine($"Число {num1_5} больше {num2_5}");
            }
            else
            {
                Console.WriteLine($"Число {num2_5} больше {num1_5}");
            }

            //Задание 6
            Console.WriteLine();
            Console.WriteLine("Задание 6");
            Console.Write("Введите число 1: ");
            int num1_6 = int.Parse(Console.ReadLine());
            Console.Write("Введите число 2: ");
            int num2_6 = int.Parse(Console.ReadLine());
            Console.Write("Введите дейсвие +, -, *, /: ");
            char action_6 = char.Parse(Console.ReadLine());
            if (action_6 == '+')
            {
                Console.WriteLine($"{num1_6} + {num2_6} = {num1_6 + num2_6}");
            }
            else if (action_6 == '-')
            {
                Console.WriteLine($"{num1_6} - {num2_6} = {num1_6 - num2_6}");
            }
            else if (action_6 == '*')
            {
                Console.WriteLine($"{num1_6} * {num2_6} = {num1_6 * num2_6}");
            }
            else if (action_6 == '/')
            {
                Console.WriteLine($"{num1_6} / {num2_6} = {num1_6 / num2_6}");
            }
            else
            {
                Console.WriteLine("Неврное действие");
            }

            //Задание 7
            Console.WriteLine();
            Console.WriteLine("Задание 7");
            Console.Write("Введите номер дня недели: ");
            int day = int.Parse(Console.ReadLine());
            switch (day)
            {
                case 1:
                    Console.WriteLine("Понедельник");
                    break;
                case 2:
                    Console.WriteLine("Вторник");
                    break;
                case 3:
                    Console.WriteLine("Среда");
                    break;
                case 4:
                    Console.WriteLine("Четверг");
                    break;
                case 5:
                    Console.WriteLine("Пятница");
                    break;
                case 6:
                    Console.WriteLine("Суббота");
                    break;
                case 7:
                    Console.WriteLine("Воскресенье");
                    break;
            }

            //Задание 8
            Console.WriteLine();
            Console.WriteLine("Задание 8");
            Console.Write("Введите число 1: ");
            int num1_8 = int.Parse(Console.ReadLine());
            Console.Write("Введите число 2: ");
            int num2_8 = int.Parse(Console.ReadLine());
            Console.Write("Введите дейсвие +, -, *, /: ");
            char action_8 = char.Parse(Console.ReadLine());
            switch (action_8)
            {
                case '+':
                    Console.WriteLine($"{num1_8} + {num2_8} = {num1_8 + num2_8}");
                    break;
                case '-':
                    Console.WriteLine($"{num1_8} - {num2_8} = {num1_8 - num2_8}");
                    break;
                case '*':
                    Console.WriteLine($"{num1_8} * {num2_8} = {num1_8 * num2_8}");
                    break;
                case '/':
                    Console.WriteLine($"{num1_8} / {num2_8} = {num1_8 / num2_8}");
                    break;
            }

            //Задание 9
            Console.WriteLine();
            Console.WriteLine("Задание 9");
            Console.Write("Выберите сложность игры от 1 до 3: ");
            int level = int.Parse(Console.ReadLine());
            switch (level)
            {
                case 1:
                    Console.WriteLine("Лекий уровень");
                    break;
                case 2:
                    Console.WriteLine("Средний уровень");
                    break;
                case 3:
                    Console.WriteLine("Сложный уровень");
                    break;
            }

            //Задание 10
            //namespace Program - пространство имен
            //internal class Program - главный класс программы
            //static int health = 100; - значение здоровья персонажа
            //static void Main(string[] args) - метод, который запускается при старте программы и ничего не возращает
            //Console.WriteLine($"Здоровье персонажа: {health}"); - выводит текущее здоровье персонажа
            //TakeDamage(30); - вызвает метод с параметром для нанесения урона персонажу
            //static void TakeDamage(int damage) - метод, который отвечает за нанесение урона
            //health -= damage; - отнимает значение урона из значения здоровья персонажа
            //Console.WriteLine($"Персонаж получил {damage} урона.\nТекущее здоровье: {health}."); - выводит значение полученного урона и текущего здровья

            //Задание 11
            Console.WriteLine();
            Console.WriteLine("Задание 11");
            Console.Write("Выберите класс персонажа (воин, маг, разбойник, паладин, варвар, охотник, друид, жрец): ");
            string class_weapon = Console.ReadLine();
            string[] close_combat = ["воин", "разбойник", "варвар", "друид"];
            string[] distant_combat = ["маг", "паладин", "жрец", "охотник"];
            if (close_combat.Contains(class_weapon.ToLower()))
            {
                Console.WriteLine($"Персонаж {class_weapon} - ближний бой");
            }
            else if (distant_combat.Contains(class_weapon.ToLower()))
            {
                Console.WriteLine($"Персонаж {class_weapon} - дальний бой");
            }
            else
            {
            Console.WriteLine($"Персонаж {class_weapon} не найден");
            }

            //Задание 12
            Console.WriteLine();
            Console.WriteLine("Задание 12");
            Console.Write("Введите число 1: ");
            int num1_12 = int.Parse(Console.ReadLine());
            Console.Write("Введите число 2: ");
            int num2_12 = int.Parse(Console.ReadLine());
            Console.Write("Введите число 3: ");
            int num3_12 = int.Parse(Console.ReadLine());
            int sum_positive_numbers = 0;
            if (num1_12 > 0)
            {
                sum_positive_numbers += num1_12;
            }
            if (num2_12 > 0)
            {
                sum_positive_numbers += num2_12;
            }
            if (num3_12 > 0)
            {
                sum_positive_numbers += num3_12;
            }
            Console.WriteLine($"Сумма положительных чисел равна {sum_positive_numbers}");

            //Задание 13
            Console.WriteLine();
            Console.WriteLine("Задание 13");
            Console.WriteLine("Вы — отважный искатель приключений, отправившийся в Темный Лабиринт, \r\nчтобы найти легендарного Dungeon Master’а. Вам предстоит пройти через несколько \r\nкомнат, каждая из которых может иметь свои опасности и сокровища.");
            Console.WriteLine("Вы стоите перед первой дверью. Перед вами два пути:");
            Console.WriteLine("Путь А: Войти в комнату с огромным драконом. ");
            Console.WriteLine("Путь B: Пойти по темному коридору.");
            string way = Console.ReadLine();
            switch (way)
            {
                case "А" or "A":
                    Console.WriteLine("Вам нужно будет ответить на загадку дракона:");
                    Console.WriteLine("Дракон говорит: \"Кто не дышит, но живет; хоть не нужно — много пьет; и в \r\nжизни, и в смерти тело как лед.\"");
                    Console.Write("Ваш ответ: ");
                    if (Console.ReadLine().ToLower() == "рыба")
                    {
                        Console.WriteLine("Дракон открыл дверь в следующую комнату");
                    }
                    else
                    {
                        Console.WriteLine("Вас съел дракон!");
                    }
                        break;
                case "В" or "B":
                    Console.WriteLine("Вас ждет темная комната с двумя дверями:");
                    Console.Write("Выберите дверь 1 или 2: ");
                    int door_number = int.Parse(Console.ReadLine());
                    switch (door_number)
                    {
                        case 1:
                            Console.WriteLine("Вы нашли сокровища Dungeon Master’а!");
                            break;
                        case 2:
                            Console.WriteLine("Вы попали в ловушку с ядовитыми шипами.");
                            break;
                    }
                    break;
            }


        }
    }
}