using Product.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Domain.Entities
{
    public sealed class Product : BaseEntity
    {
        public string Name { get; set; }
        public string ProductCode { get; set; }
        public string Description { get; set; }
        public string Slug { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
