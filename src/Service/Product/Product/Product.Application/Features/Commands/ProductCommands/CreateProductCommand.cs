using MediatR;
using Product.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Commands.ProductCommands
{
    public class CreateProductCommand : IRequest<Result<Guid>>
    {
        public string Name { get; set; }
        public string ProductCode { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Slug { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; }
        public Guid CategoryId { get; set; }
    }
}
