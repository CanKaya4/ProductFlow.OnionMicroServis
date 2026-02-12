using MediatR;
using Product.Application.Features.Results.ProductResult;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Queries.ProductQueries
{
    public class GetProductQuery : IRequest<List<GetProductQueryResult>>
    {
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? PageSize { get; set; }
        public int? PageNumber { get; set; }
        public Guid? CategoryId { get; set; }
    }
}
