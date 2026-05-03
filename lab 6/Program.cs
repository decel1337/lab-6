using System;
using TextLibrary;

namespace TextApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            // Створення об'єкта-тексту
            TextContainer myText = new TextContainer();

            // Додавання рядків
            myText.AddLine(new TextLine("Привіт! Це перший рядок."));
            myText.AddLine(new TextLine("Сьогодні 2026 рік, а це 2-й рядок."));
            myText.AddLine(new TextLine("Тут є ще цифри: 5, 8 та 13."));

            PrintText(myText);

            // Демонстрація заміни
            Console.WriteLine("\n--- Заміна 1-го рядка ---");
            myText.ReplaceLine(0, new TextLine("Оновлений перший рядок без цифр."));
            PrintText(myText);

            // Демонстрація видалення
            Console.WriteLine("\n--- Видалення останнього рядка ---");
            myText.RemoveLine(myText.LineCount - 1);
            PrintText(myText);

            // Робота інтерфейсу (витягування цифр)
            Console.WriteLine($"\nВсі знайдені цифри у тексті: {myText.ExtractDigits()}");

            // Очищення
            myText.ClearText();
            Console.WriteLine($"\nТекст очищено. Кількість рядків: {myText.LineCount}");

            Console.ReadLine();
        }

        static void PrintText(TextContainer text)
        {
            Console.WriteLine($"Кількість рядків: {text.LineCount}");
            for (int i = 0; i < text.LineCount; i++)
            {
                Console.WriteLine($"[{i}] {text.GetLineContent(i)}");
            }
        }
    }
}