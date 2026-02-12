using Microsoft.EntityFrameworkCore.Storage;
using Product.Domain.Entities;
using Product.Domain.Interfaces;
using Product.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ProductDbContext _context;
        private IDbContextTransaction _transaction;
        private IGenericRepository<Product.Domain.Entities.Category> _categoryRepo;
        private IProductRepository _productRepo;

        public UnitOfWork(ProductDbContext context)
        {
            _context = context;
        }

      
        public IGenericRepository<Product.Domain.Entities.Category> Categories =>
            _categoryRepo ??= new GenericRepository<Product.Domain.Entities.Category>(_context);
        public IProductRepository Products =>
         _productRepo ??= new ProductRepository(_context);

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _context.Dispose();
            _transaction?.Dispose();
            GC.SuppressFinalize(this);
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
