using System;

namespace BrainwareToIdpConverter.Utilities
{
    public static class Logger
    {
        public static bool VerboseMode { get; set; } = false;

        public static void Info(string message)
        {
            Console.WriteLine($"[INFO] {message}");
        }

        public static void Verbose(string message)
        {
            if (VerboseMode)
            {
                Console.WriteLine($"[VERBOSE] {message}");
            }
        }

        public static void Warning(string message)
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[WARNING] {message}");
            Console.ForegroundColor = oldColor;
        }

        public static void Error(string message)
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine($"[ERROR] {message}");
            Console.ForegroundColor = oldColor;
        }

        public static void Success(string message)
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[SUCCESS] {message}");
            Console.ForegroundColor = oldColor;
        }
    }
}
