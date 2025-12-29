using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace l_3_patterns
{
    public class AppConfiguration
    {
        private static readonly AppConfiguration _instance;
        static AppConfiguration()
        {
            Console.WriteLine("Статический конструктор AppConfiguration вызван");
            _instance = new AppConfiguration();

            _instance.LoadConfiguration();
        }

        private AppConfiguration()
        {
            Console.WriteLine("Конструктор экземпляра AppConfiguration вызван");
            Settings = new System.Collections.Generic.Dictionary<string, string>();
        }

        // Публичное статическое свойство для доступа к единственному экземпляру
        public static AppConfiguration Instance => _instance;

        // Свойства
        public string AppName { get; private set; } = "My Application";
        public string Version { get; private set; } = "1.0.0";
        public bool DebugMode { get; private set; }
        public System.Collections.Generic.Dictionary<string, string> Settings { get; }

        // Метод для загрузки конфигурации
        private void LoadConfiguration()
        {
            Settings["Database"] = "Server = localhost;Database = MyDB";
            Settings["ApiKey"] = "aaa111-ddd444";
            Settings["LogLevel"] = "Information";
            DebugMode = true;
            Console.WriteLine($"Конфигурация загружена: {Settings.Count} настроек");
        }

        // Методы для работы с конфигурацией
        public string? GetSetting(string key) => Settings.TryGetValue(key, out string? value) ? value : null;

        public void DisplayConfig()
        {
            Console.WriteLine($"Конфигурация приложения");
            Console.WriteLine($"Приложение: {AppName}");
            Console.WriteLine($"Версия: {Version}");
            Console.WriteLine($"Режим отладки: {DebugMode}");
            Console.WriteLine($"Количество настроек: {Settings.Count}");

            foreach (var setting in Settings)
            {
                Console.WriteLine($"  {setting.Key}: {setting.Value}");
            }
        }
    }
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("1.Первое обращение к AppConfiguration.Instance:");
            // При первом обращении вызовется статический конструктор
            var config1 = AppConfiguration.Instance;
            config1.DisplayConfig();
            Console.WriteLine("\n2.Второе обращение к AppConfiguration.Instance:");
            // При втором обращении статический конструктор НЕ вызывается
            var config2 = AppConfiguration.Instance;
            Console.WriteLine("конструктор не вызвался");
            // Проверяем, что это один и тот же объект
            Console.WriteLine($"config1 и config2 - один объект?: {ReferenceEquals(config1, config2)}");
            Console.WriteLine($"Значение настройки Database: {config2.GetSetting("Database")}");
        }
    }

}
