using Eurotherm.SecMan.Data.Entities;
using Eurotherm.SecMan.Data.Repository.GenericRepository;
using Eurotherm.SecMan.Data.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Data.Repository.Repository
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly Db _context;

        public ProductRepository(Db context) : base(context)
        {
            _context = context;
        }


        public async Task<Product?> GetProductByName(string name)
        {
            var product = await _context.Product
                                        .Where(x => x.Name.ToLower().Equals(name.ToLower()))
                                        .FirstOrDefaultAsync();
            return product;
        }


        public async Task<Product?> CheckIfProductNameIsTaken(string name,ulong id)
        {
            var product = await _context.Product
                            .Where(x => x.Name.ToLower().Equals(name.ToLower()) &&
                                        x.Id != id)
                            .FirstOrDefaultAsync();
            return product;
        }
    }
}
