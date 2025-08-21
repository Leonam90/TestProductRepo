using Eurotherm.SecMan.Data.Entities;
using Eurotherm.SecMan.Data.Repository.IRepository;
using Eurotherm.SecMan.Data.Repository.Repository;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Data.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Db _context;
        private IDbContextTransaction _transaction;

        public UnitOfWork(Db context)
        {
            _context = context;
        }

        public IProductRepository ProductRepository => new ProductRepository(_context);


        public async Task<int> SaveChangesAsync()
        {
            if (_transaction == null)
            {
                return await _context.SaveChangesAsync();
            }
            return 0;
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                await _transaction.CommitAsync();
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
        }


        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                _transaction.Dispose();
                _transaction = null;
            }
        }
    }
}
