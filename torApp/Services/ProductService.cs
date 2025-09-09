
using toreApp.Services.Abstract;
using toreApp.Services;
using toreAppProject.Entities;

namespace toreApp.Services
{
    public class ProductService : BaseService, IProductService
    {
        public ProductService(toreAppDatabase database) : base(database)
        {
        }

        public void Add(Product item)
        {
            throw new NotImplementedException();
        }

        public List<Product> GetAll()
        {
            throw new NotImplementedException();
        }

        public Product GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Product GetByName(string name)
        {
            throw new NotImplementedException();
        }

        public void Remove(Product item)
        {
            throw new NotImplementedException();
        }
    }
}