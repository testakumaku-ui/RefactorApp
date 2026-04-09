using System;

namespace RefactorApp
{
    class Program
    {
        static void Main()
        {
            var calc = new OrderCalculator();

            decimal result = calc.CalculateTotal(
                price: 1000,
                quantity: 6,
                discountPercent: 10,
                shippingCost: 200
            );

            Console.WriteLine($"Итоговая сумма: {result}");
        }
    }
}