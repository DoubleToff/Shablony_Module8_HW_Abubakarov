using System;

public interface IBeverage
{
    string GetDescription();
    double Cost();
}

public class Americano : IBeverage
{
    public string GetDescription() => "Американо";
    public double Cost() => 120;
}

public class Cappuccino : IBeverage
{
    public string GetDescription() => "Капучино";
    public double Cost() => 170;
}

public class Latte : IBeverage
{
    public string GetDescription() => "Латте";
    public double Cost() => 180;
}

public class Matcha : IBeverage
{
    public string GetDescription() => "Матча";
    public double Cost() => 190;
}

public abstract class BeverageDecorator : IBeverage
{
    protected IBeverage beverage;

    public BeverageDecorator(IBeverage beverage)
    {
        this.beverage = beverage;
    }

    public virtual string GetDescription() => beverage.GetDescription();
    public virtual double Cost() => beverage.Cost();
}

public class SoyMilk : BeverageDecorator
{
    public SoyMilk(IBeverage beverage) : base(beverage) { }

    public override string GetDescription() => beverage.GetDescription() + ", Соевое молоко";
    public override double Cost() => beverage.Cost() + 40;
}

public class Caramel : BeverageDecorator
{
    public Caramel(IBeverage beverage) : base(beverage) { }

    public override string GetDescription() => beverage.GetDescription() + ", Карамель";
    public override double Cost() => beverage.Cost() + 35;
}

public class Chocolate : BeverageDecorator
{
    public Chocolate(IBeverage beverage) : base(beverage) { }

    public override string GetDescription() => beverage.GetDescription() + ", Шоколад";
    public override double Cost() => beverage.Cost() + 45;
}

public class Cinnamon : BeverageDecorator
{
    public Cinnamon(IBeverage beverage) : base(beverage) { }

    public override string GetDescription() => beverage.GetDescription() + ", Корица";
    public override double Cost() => beverage.Cost() + 20;
}

public interface IPaymentProcessor
{
    void ProcessPayment(double amount);
}

public class PayPalPaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"[PayPal] Оплата на сумму {amount} тенге успешно выполнена.");
    }
}

public class StripePaymentService
{
    public void MakeTransaction(double totalAmount)
    {
        Console.WriteLine($"[Stripe] Транзакция на {totalAmount} тенге прошла успешно.");
    }
}

public class StripePaymentAdapter : IPaymentProcessor
{
    private StripePaymentService _stripeService;

    public StripePaymentAdapter(StripePaymentService stripeService)
    {
        _stripeService = stripeService;
    }

    public void ProcessPayment(double amount)
    {
        _stripeService.MakeTransaction(amount);
    }
}

public class KaspiPaymentService
{
    public void SendKaspiPayment(double sum)
    {
        Console.WriteLine($"[Kaspi.kz] Платёж на сумму {sum} тенге успешно проведён через Kaspi!");
    }
}

public class KaspiPaymentAdapter : IPaymentProcessor
{
    private KaspiPaymentService _kaspiService;

    public KaspiPaymentAdapter(KaspiPaymentService kaspiService)
    {
        _kaspiService = kaspiService;
    }

    public void ProcessPayment(double amount)
    {
        _kaspiService.SendKaspiPayment(amount);
    }
}

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        IBeverage drink1 = new Cappuccino();
        drink1 = new Caramel(drink1);
        drink1 = new Chocolate(drink1);
        drink1 = new Cinnamon(drink1);

        Console.WriteLine($"Ваш напиток: {drink1.GetDescription()}");
        Console.WriteLine($"Итоговая стоимость: {drink1.Cost()} тенге\n");

        IBeverage drink2 = new Matcha();
        drink2 = new SoyMilk(drink2);
        drink2 = new Cinnamon(drink2);

        Console.WriteLine($"Ваш напиток: {drink2.GetDescription()}");
        Console.WriteLine($"Итоговая стоимость: {drink2.Cost()} тенге\n");

        IPaymentProcessor paypal = new PayPalPaymentProcessor();
        IPaymentProcessor stripe = new StripePaymentAdapter(new StripePaymentService());
        IPaymentProcessor kaspi = new KaspiPaymentAdapter(new KaspiPaymentService());

        double total = drink1.Cost();

        Console.WriteLine("Выберите способ оплаты:");
        Console.WriteLine("1 - PayPal");
        Console.WriteLine("2 - Stripe");
        Console.WriteLine("3 - Kaspi");
        Console.Write("Введите номер: ");
        string choice = Console.ReadLine();

        IPaymentProcessor selectedProcessor = paypal;
        if (choice == "2") selectedProcessor = stripe;
        else if (choice == "3") selectedProcessor = kaspi;

        selectedProcessor.ProcessPayment(total);

        Console.WriteLine("\nОплата завершена. Спасибо за покупку!");
    }
}
