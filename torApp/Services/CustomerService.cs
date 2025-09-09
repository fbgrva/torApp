
using toreApp.Services.Abstract;
using toreApp.Entities;

using toreApp.Services;

namespace StoreApp.Services
{
    class CustomerService : BaseService, ICustomerService
    {
        public CustomerService(toreAppDatabase database) : base(database)
        {
        }
        public void Add(Customer item)
        {
            throw new NotImplementedException();
        }

        public List<Customer> GetAll()
        {
            throw new NotImplementedException();
        }

        public Customer GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Remove(Customer item)
        {
            throw new NotImplementedException();
        }
    };
}
