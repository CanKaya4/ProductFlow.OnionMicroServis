using MediatR;
using Product.Application.Features.Results.ProductResult;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Queries.ProductQueries
{
    public class GetProductByIdQuery : IRequest<GetProductByIdQueryResult>
    {
        public Guid Id { get; set; }
        public GetProductByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
