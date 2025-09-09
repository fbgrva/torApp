using toreApp.Context;

namespace toreApp.Services
{
    public abstract class BaseService
    {
        protected StoreAppDbContext _context;
        public BaseService(toreAppDatabase database)
        {
            _context = new StoreAppDbContext();
        }
    }
}