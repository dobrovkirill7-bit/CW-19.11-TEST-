using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Text;

namespace CW_19._11__TEST_
{
    internal class CalculateLog
    {
        private readonly string _filePath;

        public CalculateLog(string filePath)
        {
            _filePath = filePath;
        }

        public void Log(string message)
        {
            int ask = 0;

            while (ask != 1 || ask != 2)
            {
                Console.WriteLine("Where do output?");
                Console.WriteLine("1 - In file");
                Console.WriteLine("2 - In console");
                ask = int.Parse(Console.ReadLine());

                if (ask == 1 || ask == 2)
                {
                    break;
                }
            }

            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [Info] {message}"; // backing ready "format" log file with type data DateTime (.Now showing time on the server)

            if (ask == 1)
            {
                File.AppendAllText(_filePath, line + Environment.NewLine); // with method AppendAllText we are input where need save info(filepath), Environment - doing translate \n for OS
            }
            else
            {
                Console.WriteLine(line);
            }
        }

        public void LogError(string message, Exception? ex = null)
        {
            string fullMessage = ex is null ? message : $"{message} Message: {ex.Message}";

            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [Error] {fullMessage}";

            Console.WriteLine(line);
            File.AppendAllText(_filePath, line + Environment.NewLine);
        }
    }
}
