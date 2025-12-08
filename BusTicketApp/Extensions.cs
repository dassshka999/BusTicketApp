using System;
using System.Text.RegularExpressions;

namespace BusTicketApp
{
    public static class Extensions
    {
        // Валидация ФИО — минимум 2 слова, первые буквы заглавные (лат/кириллица)
        public static bool IsValidFullName(this string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            var parts = s.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) return false;
            foreach (var p in parts)
            {
                if (p.Length < 2) return false;
                // начало буквой, остальные буквы/тире
                if (!Regex.IsMatch(p, @"^[\p{L}][\p{L}\-']+$", RegexOptions.Compiled)) return false;
            }
            return true;
        }

        // Телефон: допускаем + и цифры, длина 10..15 цифр
        public static bool IsValidPhone(this string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            var digits = Regex.Replace(s, @"[^\d]", "");
            return digits.Length >= 10 && digits.Length <= 15;
        }

        // Паспорт — допускаем либо формат "XXXX XXXXXX" (4 и 6 цифр) или "AA######" (2 буквы + 6 цифр)
        public static bool IsValidPassport(this string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            var t = s.Trim().Replace(" ", "");
            // 10 digits? or 8+? Let's accept:
            if (Regex.IsMatch(t, @"^\d{10}$")) return true; // 4+6 without space
            if (Regex.IsMatch(t, @"^[A-Za-zА-Яа-я]{2}\d{6}$")) return true; // 2 letters + 6 digits
            if (Regex.IsMatch(t, @"^\d{4}\d{6}$")) return true;
            return false;
        }
    }
}
