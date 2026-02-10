using Microsoft.EntityFrameworkCore;
using Product.Domain.Interfaces;
using Product.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Product.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Domain.Entities.Product>, IProductRepository
    {
        public ProductRepository(ProductDbContext context) : base(context)
        {
        }
        public async Task<Domain.Entities.Product> GetBySlugAsync(string slug, params Expression<Func<Domain.Entities.Product, object>>[] includes)
        {
            IQueryable<Domain.Entities.Product> query = _context.Products.AsNoTracking();

            foreach (var item in includes)
            {
                query = query.Include(item);
            }
            return await query.FirstOrDefaultAsync(x => x.Slug == slug);
        }
    }
}
