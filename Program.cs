using System;
using System.Globalization;
using System.Text;

namespace Lab4Branching
{
    internal class Program
    {
        static void Main()
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("uk-UA");
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Оцінка за бал ===");

            if (!TryReadScore(out int score))
            {
                Console.WriteLine("Розрахунок не виконано через помилку введення балу.");
                return;
            }

            if (!TryReadFlag(out bool hasScholarship))
            {
                Console.WriteLine("Розрахунок не виконано через помилку введення ознаки.");
                return;
            }

            string national = GetNationalGrade(score);
            string ects = GetEctsGrade(score);
            string category = GetCategory(score, hasScholarship);
            double share = score / 100.0;

            Console.WriteLine();
            Console.WriteLine($"Бал: {score:F2} з 100,00");
            Console.WriteLine($"Частка від максимального балу: {share:F2}");
            Console.WriteLine($"Відсоток виконання: {share:P0}");
            Console.WriteLine($"Національна оцінка: {national}");
            Console.WriteLine($"Оцінка ECTS: {ects}");
            Console.WriteLine($"Категорія результату: {category}");
        }

        static bool TryReadScore(out int score)
        {
            Console.Write("Введіть бал від 0 до 100: ");
            string text = (Console.ReadLine() ?? string.Empty).Trim();

            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out score))
            {
                Console.WriteLine("Помилка: потрібне ціле число від 0 до 100.");
                return false;
            }

            if (!(score >= 0 && score <= 100))
            {
                Console.WriteLine("Помилка: бал має бути від 0 до 100.");
                return false;
            }

            return true;
        }

        static bool TryReadFlag(out bool value)
        {
            Console.Write("Чи підтверджено стипендію (так/ні): ");
            string text = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

            if (text == "так" || text == "т" || text == "yes" || text == "y")
            {
                value = true;
                return true;
            }

            if (text == "ні" || text == "н" || text == "no" || text == "n")
            {
                value = false;
                return true;
            }

            value = false;
            Console.WriteLine("Помилка: введіть «так» або «ні».");
            return false;
        }

        static string GetNationalGrade(int score)
        {
            if (score >= 90)
            {
                return "відмінно";
            }
            else if (score >= 75)
            {
                return "добре";
            }
            else if (score >= 60)
            {
                return "задовільно";
            }
            else
            {
                return "незадовільно";
            }
        }

        static string GetEctsGrade(int score)
        {
            return score switch
            {
                >= 90 => "A",
                >= 82 => "B",
                >= 72 => "C",
                >= 64 => "D",
                >= 60 => "E",
                >= 35 => "FX",
                _ => "F"
            };
        }

        static string GetCategory(int score, bool hasScholarship)
        {
            return score switch
            {
                >= 90 and <= 100 when hasScholarship => "відмінний результат із підтвердженою стипендією",
                >= 90 => "відмінний результат",
                >= 75 => "достатній результат",
                >= 60 => "задовільний результат",
                _ => "незадовільний результат"
            };
        }
    }
}
