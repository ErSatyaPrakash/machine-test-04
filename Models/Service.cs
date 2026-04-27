using System;
using System.Collections.Concurrent;

namespace machine_test_04.Models
{
    public class Service
    {
        private class Entry
        {
            public string Code { get; set; }
            public DateTime ExpiresAt { get; set; }
        }
        private static readonly ConcurrentDictionary<string, Entry> Store = new ConcurrentDictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
        private static readonly Random Rng = new Random();

        public static string GenerateOtp(string key, int length = 6, int ttlMinutes = 5)
        {
            if (string.IsNullOrWhiteSpace(key)) throw new ArgumentNullException(nameof(key));

            var code = Rng.Next((int)Math.Pow(10, length - 1), (int)Math.Pow(10, length)).ToString();
            var entry = new Entry
            {
                Code = code,
                ExpiresAt = DateTime.UtcNow.AddMinutes(ttlMinutes)
            };

            Store.AddOrUpdate(key, entry, (_, __) => entry);
            return code;
        }

        public static bool VerifyOtp(string key, string code)
        {
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(code)) return false;

            if (!Store.TryGetValue(key, out var entry)) return false;
            if (DateTime.UtcNow > entry.ExpiresAt) { Store.TryRemove(key, out _); return false; }

            var ok = string.Equals(entry.Code, code, StringComparison.Ordinal);
            if (ok) Store.TryRemove(key, out _);
            return ok;
        }

        public static string GeneratePassword(int length = 8)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var password = new char[length];
            for (int i = 0; i < length; i++)
            {
                password[i] = chars[Rng.Next(chars.Length)];
            }
            return new string(password);
        }




    }
}