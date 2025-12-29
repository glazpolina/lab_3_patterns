using System;

// Продукт
public class Pizza
{
    public string? Dough { get; set; }
    public string? Sauce { get; set; }
    public string? Topping { get; set; }

    // Конструктор с параметрами
    public Pizza(string dough = "", string sauce = "", string topping = "")
    {
        Dough = dough;
        Sauce = sauce;
        Topping = topping;
    }
    public override string ToString()
    {
        return $"Pizza {{ Dough = '{Dough}', Sauce = '{Sauce}', Topping = '{Topping}' }}";
    }
}

// Интерфейс строителя
public interface IPizzaBuilder
{
    void BuildDough();
    void BuildSauce();
    void BuildTopping();
    Pizza GetResult();
}

// Конкретный строитель
public class HawaiianPizzaBuilder : IPizzaBuilder
{
    private Pizza _pizza;

    public HawaiianPizzaBuilder()
    {
        _pizza = new Pizza();
    }

    public void BuildDough()
    {
        _pizza.Dough = "cross";
    }

    public void BuildSauce()
    {
        _pizza.Sauce = "mild";
    }

    public void BuildTopping()
    {
        _pizza.Topping = "ham+pineapple";
    }

    public Pizza GetResult()
    {
        if (string.IsNullOrEmpty(_pizza.Dough) ||
            string.IsNullOrEmpty(_pizza.Sauce) ||
            string.IsNullOrEmpty(_pizza.Topping))
        {
            throw new InvalidOperationException("Pizza is not fully constructed");
        }
        return _pizza;
    }
}

// Директор
public class PizzaDirector
{
    private readonly IPizzaBuilder _builder;

    public PizzaDirector(IPizzaBuilder builder)
    {
        _builder = builder;
    }

    public void ConstructPizza()
    {
        _builder.BuildDough();
        _builder.BuildSauce();
        _builder.BuildTopping();
    }
}

// Пример использования
/*public class Builder
{
    public static void Main()
    {
        try { 
        // Создаем строителя
        IPizzaBuilder builder = new HawaiianPizzaBuilder();

        // Создаем директора с указанием строителя
        PizzaDirector director = new(builder);

        // Строим пиццу
        director.ConstructPizza();

        // Получаем результат
        Pizza pizza = builder.GetResult();

        // Выводим результат
        Console.WriteLine(pizza); 
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
*/