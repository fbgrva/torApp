using toreAppProject.Entities;
using toreApp.Entities;

namespace toreApp.Entities
{
    public class Order : BaseEntity
    {
        public int CustomerId { get; set; }
        public string? OrderNumber { get; set; }
        public double TotalPrice { get; set; }
        public List<Product>? Products { get; set; }
        public Customer? Customer { get; set; }

    }
}