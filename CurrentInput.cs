using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Calculator
{
    internal class CurrentInput
    {
        public void Validator(TextBox tb)
        {
            // Убираем все нецифровые символы кроме запятой
            string cleaned = new string(tb.Text.Where(c => char.IsDigit(c) || c == ',' || c == '-').ToArray());
            // Убираем ведущие нули
            cleaned = Regex.Replace(cleaned, @"^0+(\d)", "$1");
            //Ограничеваем количество символов в поле
            if(cleaned.Length > 9 || (cleaned.Length > 9 && cleaned.StartsWith("-")))
            {
                cleaned = cleaned.Substring(0, cleaned.Length -1);
            }
            //Форматируем пробелы в строке
            tb.Text = FormatNumberWithSpaces(cleaned);

        }
       

        private string FormatNumberWithSpaces(string input)
        {
            var parts = input.Split(',');
            string integerPart = parts[0];
            string decimalPart = parts.Length > 1 ? "," + parts[1] : "";

            for (int i = integerPart.Length - 3; i > 0; i -= 3)
            {
                integerPart = integerPart.Insert(i, " ");
            }

            return integerPart + decimalPart;
        }
    }
}
