using Product.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Domain.Entities
{
    public sealed class Category : BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Product> Products { get; set; }
    }
}
