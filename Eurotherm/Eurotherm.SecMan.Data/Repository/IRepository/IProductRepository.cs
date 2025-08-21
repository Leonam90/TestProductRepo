using Eurotherm.SecMan.Data.Entities;
using Eurotherm.SecMan.Data.Repository.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Data.Repository.IRepository
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<Product?> CheckIfProductNameIsTaken(string name, ulong id);
        Task<Product?> GetProductByName(string name);
    }
}
