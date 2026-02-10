using Microsoft.EntityFrameworkCore;
using Product.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Infrastructure.Context
{
    public class ProductDbContext :  DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
        {
            
        }
        public DbSet<Category> Categories { get; set;  }
        public DbSet<Domain.Entities.Product>  Products { get; set;  }

     
    }
}
