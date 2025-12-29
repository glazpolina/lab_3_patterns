using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace l_3_patterns
{
    // Интерфейс для продукта (логгера)
    public interface ILogger
    {
        void Log(string message);
    }

    // Конкретный продукт: Файловый логгер
    public class FileLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"Logging to file: {message}");
        }
    }

    // Конкретный продукт: Консольный логгер
    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"Logging to console: {message}");
        }
    }

    // Абстрактный создатель (фабрика)
    public abstract class LoggerFactory
    {
        // Фабричный метод (абстрактный)
        public abstract ILogger CreateLogger();

        // Метод, использующий фабричный метод
        public void LogMessage(string message)
        {
            ILogger logger = CreateLogger();
            logger.Log(message);
        }
    }

    // Конкретный создатель: Фабрика для файлового логгера
    public class FileLoggerFactory : LoggerFactory
    {
        public override ILogger CreateLogger()
        {
            return new FileLogger();
        }
    }

    // Конкретный создатель: Фабрика для консольного логгера
    public class ConsoleLoggerFactory : LoggerFactory
    {
        public override ILogger CreateLogger()
        {
            return new ConsoleLogger();
        }
    }

    // Пример использования
   /* public class Program
    {
        public static void Main()
        {
            // Использование фабрики файловых логгеров
            LoggerFactory fileLoggerFactory = new FileLoggerFactory();
            fileLoggerFactory.LogMessage("Это сообщение будет записано в файл");

            // Использование фабрики консольных логгеров
            LoggerFactory consoleLoggerFactory = new ConsoleLoggerFactory();
            consoleLoggerFactory.LogMessage("Это сообщение будет выведено в консоль");

            // Прямое использование фабричного метода
            ILogger logger = fileLoggerFactory.CreateLogger();
            logger.Log("Другое сообщение для файла");
        }
    }*/
}
