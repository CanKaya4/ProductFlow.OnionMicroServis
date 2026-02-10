using Microsoft.EntityFrameworkCore;
using Product.Domain.Interfaces;
using Product.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Domain.Entities.Product>, IProductRepository
    {
        public ProductRepository(ProductDbContext context) : base(context)
        {
        }
        public async Task<Domain.Entities.Product> GetBySlugAsync(string slug)
        {
            return await _context.Products.Include(x => x.Category).FirstOrDefaultAsync(x => x.Slug == slug);
        }
    }
}
