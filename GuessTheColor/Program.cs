using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessTheColor

{
    class Program
    {
        // Массив доступных цветов
        static ConsoleColor[] colors = new ConsoleColor[]
        {
            ConsoleColor.Blue,
            ConsoleColor.Green,
            ConsoleColor.Red,
            ConsoleColor.Cyan,
            ConsoleColor.Yellow,
            ConsoleColor.Magenta,
            ConsoleColor.White
        };

        // Массив названий цветов на русском (соответствуют индексам в массиве colors)
        static string[] colorNames = new string[]
        {
            "Синий",
            "Зеленый",
            "Красный",
            "Голубой",
            "Желтый",
            "Пурпурный",
            "Белый"
        };

        static int score = 0;
        static int totalQuestions = 0;
        static Random random = new Random();

        static void Main(string[] args)
        {
            Console.WriteLine("=== ИГРА 'ЦВЕТ ТЕКСТА' ===");
            Console.WriteLine("Правила:");
            Console.WriteLine("1. На экране появляется слово - название цвета");
            Console.WriteLine("2. Это слово написано каким-то цветом");
            Console.WriteLine("3. Введите цвет текста (не то, что написано!)");
            Console.WriteLine("4. Пример: если слово 'Зеленый' написано красным, введите 'Красный'");
            Console.WriteLine("\nДля выхода введите 'выход'\n");

            bool play = true;

            while (play)
            {
                PlayRound();

                Console.Write("\nПродолжить игру? (да/нет): ");
                string answer = Console.ReadLine().ToLower();

                if (answer == "нет" || answer == "n" || answer == "no")
                {
                    play = false;
                }
                Console.WriteLine();
            }

            ShowStatistics();
            Console.WriteLine("\nСпасибо за игру! Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void PlayRound()
        {
            // Выбираем случайное слово (название цвета)
            int wordIndex = random.Next(colorNames.Length);
            string word = colorNames[wordIndex];

            // Выбираем случайный цвет для отображения слова
            int colorIndex = random.Next(colors.Length);
            ConsoleColor currentColor = colors[colorIndex];

            // Отображаем слово выбранным цветом
            Console.ForegroundColor = currentColor;
            Console.WriteLine($"\nСлово: {word}");
            Console.ResetColor();

            // Показываем доступные цвета
            Console.Write("Доступные цвета: ");
            for (int i = 0; i < colorNames.Length; i++)
            {
                Console.Write($"{colorNames[i]}");
                if (i < colorNames.Length - 1) Console.Write(", ");
            }
            Console.WriteLine();

            // Получаем ответ игрока
            Console.Write("Ваш ответ: ");
            string userAnswer = Console.ReadLine().Trim();

            // Проверяем на команду выхода
            if (userAnswer.ToLower() == "выход" || userAnswer.ToLower() == "exit")
            {
                ShowStatistics();
                Environment.Exit(0);
            }

            totalQuestions++;

            // Проверяем ответ
            if (userAnswer.Equals(colorNames[colorIndex], StringComparison.OrdinalIgnoreCase))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Правильно! ✓");
                Console.ResetColor();
                score++;

                // Дополнительное сообщение, если цвет и слово совпали
                if (wordIndex == colorIndex)
                {
                    Console.WriteLine("(Цвет текста совпадает со словом!)");
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Неправильно! ✗");
                Console.ResetColor();
                Console.WriteLine($"Правильный ответ: {colorNames[colorIndex]}");
                Console.WriteLine($"Вы ввели: {userAnswer}");
            }
        }

        static void ShowStatistics()
        {
            Console.WriteLine("\n=== СТАТИСТИКА ===");
            Console.WriteLine($"Правильных ответов: {score} из {totalQuestions}");

            if (totalQuestions > 0)
            {
                double percentage = (double)score / totalQuestions * 100;
                Console.WriteLine($"Процент правильных ответов: {percentage:F1}%");

                // Оценка
                if (percentage >= 90) Console.WriteLine("Отлично! 🌟");
                else if (percentage >= 70) Console.WriteLine("Хорошо! 👍");
                else if (percentage >= 50) Console.WriteLine("Неплохо! 🙂");
                else Console.WriteLine("Попрактикуйтесь еще! 💪");
            }
        }

    }

}