using System;
using System.Collections.Generic;

namespace TextLibrary
{
    // Інтерфейс для роботи з цифрами
    public interface IDigitProcessor
    {
        string ExtractDigits();
    }
    // Клас-рядок
    public class TextLine : IDigitProcessor
    {
        // Поле закрите для прямої зміни
        private string _content;

        // Властивість лише для читання
        public string Content => _content;
        public TextLine(string content)
        {
            _content = content ?? string.Empty;
        }
        // Реалізація методу інтерфейсу
        public string ExtractDigits()
        {
            string digits = "";
            foreach (char c in _content)
            {
                if (char.IsDigit(c))
                {
                    digits += c;
                }
            }
            return digits;
        }
    }
    // Клас-контейнер
    public class TextContainer : IDigitProcessor
    {
        private List<TextLine> _lines;

        public int LineCount => _lines.Count;

        public TextContainer()
        {
            _lines = new List<TextLine>();
        }

        public void AddLine(TextLine line)
        {
            _lines.Add(line);
        }
        public bool RemoveLine(int index)
        {
            if (index >= 0 && index < _lines.Count)
            {
                _lines.RemoveAt(index);
                return true;
            }
            return false;
        }

        public bool ReplaceLine(int index, TextLine newLine)
        {
            if (index >= 0 && index < _lines.Count)
            {
                _lines[index] = newLine;
                return true;
            }
            return false;
        }
        public void ClearText()
        {
            _lines.Clear();
        }

        // Повертає рядок із символів-цифр зі всього тексту
        public string ExtractDigits()
        {
            string allDigits = "";
            foreach (var line in _lines)
            {
                allDigits += line.ExtractDigits();
            }
            return allDigits;
        }

        // Допоміжний метод для отримання рядка за індексом (для виводу в консоль)
        public string GetLineContent(int index)
        {
            if (index >= 0 && index < _lines.Count)
                return _lines[index].Content;
            return string.Empty;
        }
    }
}