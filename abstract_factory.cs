using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace l_3_patterns
{
    using System;

    // Интерфейс для продукта A
    public interface IButton
    {
        void Paint();
    }

    // Конкретный продукт A1
    public class WindowsButton : IButton
    {
        public void Paint()
        {
            Console.WriteLine("You have created a Windows button.");
        }
    }

    // Конкретный продукт A2
    public class MacButton : IButton
    {
        public void Paint()
        {
            Console.WriteLine("You have created a Mac button.");
        }
    }

    // Интерфейс для продукта B
    public interface ICheckbox
    {
        void Paint();
    }

    // Конкретный продукт B1
    public class WindowsCheckbox : ICheckbox
    {
        public void Paint()
        {
            Console.WriteLine("You have created a Windows checkbox.");
        }
    }

    // Конкретный продукт B2
    public class MacCheckbox : ICheckbox
    {
        public void Paint()
        {
            Console.WriteLine("You have created a Mac checkbox.");
        }
    }

    // Интерфейс абстрактной фабрики
    public interface IGUIFactory
    {
        IButton CreateButton();
        ICheckbox CreateCheckbox();
    }

    // Конкретная фабрика 1
    public class WindowsFactory : IGUIFactory
    {
        public IButton CreateButton()
        {
            return new WindowsButton();
        }

        public ICheckbox CreateCheckbox()
        {
            return new WindowsCheckbox();
        }
    }

    // Конкретная фабрика 2
    public class MacFactory : IGUIFactory
    {
        public IButton CreateButton()
        {
            return new MacButton();
        }

        public ICheckbox CreateCheckbox()
        {
            return new MacCheckbox();
        }
    }

    // Клиентский код
    public class Application
    {
        private readonly IButton _button;
        private readonly ICheckbox _checkbox;

        public Application(IGUIFactory factory)
        {
            _button = factory.CreateButton();
            _checkbox = factory.CreateCheckbox();
        }

        public void Paint()
        {
            _button.Paint();
            _checkbox.Paint();
        }
    }

    // Пример использования
   /* public class Program
    {
        public static void Main()
        {
            // Создаем приложение с Windows фабрикой
            var windowsApp = new Application(new WindowsFactory());
            windowsApp.Paint();

            Console.WriteLine();

            // Создаем приложение с Mac фабрикой
            var macApp = new Application(new MacFactory());
            macApp.Paint();
        }
    }*/
}
