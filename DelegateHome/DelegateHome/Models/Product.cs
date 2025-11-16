using System;

namespace DelegateHome.BaseEntity
{
    internal class Product
    {
        private static int _idCounter = 1;

        public int Id { get; private set; }
        public string Name { get; private set; }
        public double Weight { get; private set; }
        public decimal Price { get; private set; }
        public string Description { get; private set; }
        public string Color { get; private set; }
        public int CategoryId { get; private set; } // Product mütləq Category-yə bağlıdır
        public DateTime CreatedDate { get; private set; }

        public Product(string name, double weight, decimal price, string description, string color, int categoryId)
        {
            Id = _idCounter++;
            Name = name;
            Weight = weight;
            Price = price;
            Description = description;
            Color = color;
            CategoryId = categoryId;
            CreatedDate = DateTime.Now;
        }

        public void SetColor(string color)
        {
            if (!string.IsNullOrWhiteSpace(color))
                Color = color;
        }
    }
}
