
using System;

namespace CAPS_AI_Web.Helper
{
    public static class Logger
    {
        public static void LogError(Exception ex)
        {
            Console.WriteLine("ERROR");
            Console.WriteLine(ex.ToString());
        }

        public static void LogInfo(string message)
        {
            Console.WriteLine(message);
        }
    }
}
