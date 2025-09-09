using toreApp.Enums;
using System.Reflection;
using toreApp.Entities;

namespace toreApp.Entities
{
    public class Customer : BaseEntity
    {
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public Gender? Gender { get; set; }
        public List<Order>? Orders { get; set; }
    }
}