namespace ECommerce.Models;

public class Product: BaseEntity
{
        public required string Name { get; set; }

        public required string Description { get; set; }

        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }

        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }

        public required Category Category { get; set; }
}

