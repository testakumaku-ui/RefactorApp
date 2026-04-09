using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefactorApp
{
    public class OrderCalculator
    {
        private const int MaxDiscountPercent = 100;
        private const decimal FreeShippingThreshold = 5000m;
        private const decimal ProcessingFee = 1m;

        public decimal CalculateTotal(
            decimal price,
            int quantity,
            int discountPercent,
            decimal shippingCost)
        {
            ValidateInput(price, quantity, discountPercent, shippingCost);

            decimal total = price * quantity;

            // Скидка
            if (discountPercent > 0)
            {
                decimal discount = total * discountPercent / 100;
                total -= discount;
            }

            // Бесплатная доставка
            if (total > FreeShippingThreshold)
            {
                shippingCost = 0;
            }

            return total + shippingCost + ProcessingFee;
        }

        private void ValidateInput(decimal price, int quantity, int discountPercent, decimal shippingCost)
        {
            if (price < 0)
                throw new ArgumentException("Цена не может быть отрицательной");

            if (quantity < 0)
                throw new ArgumentException("Количество не может быть отрицательным");

            if (discountPercent < 0 || discountPercent > MaxDiscountPercent)
                throw new ArgumentException("Скидка должна быть от 0 до 100");

            if (shippingCost < 0)
                throw new ArgumentException("Доставка не может быть отрицательной");
        }
    }
}






