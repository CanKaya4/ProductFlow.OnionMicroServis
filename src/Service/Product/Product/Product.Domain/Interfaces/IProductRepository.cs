using Product.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Product.Domain.Interfaces
{
    public interface IProductRepository : IGenericRepository<Entities.Product>
    {
        Task<Entities.Product> GetBySlugAsync(string slug, params Expression<Func<Entities.Product, object>>[] includes);
    }
}
