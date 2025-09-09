
using toreApp.Entities;
using toreApp.Services.Abstract;

namespace toreApp.Services
{
    public class OrderService : BaseService, IOrderService
    {
        public OrderService(toreAppDatabase database) : base(database)
        {
        }

        public void Add(Order item)
        {
            throw new NotImplementedException();
        }

        public List<Order> GetAll()
        {
            throw new NotImplementedException();
        }

        public Order GetByCustomerId(int customerId)
        {
            throw new NotImplementedException();
        }

        public Order GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Remove(Order item)
        {
            throw new NotImplementedException();
        }
    }
}