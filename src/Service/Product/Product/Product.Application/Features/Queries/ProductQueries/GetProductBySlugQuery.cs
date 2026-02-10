using MediatR;
using Product.Application.Features.Results.ProductResult;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Queries.ProductQueries
{
    public class GetProductBySlugQuery : IRequest<GetProductBySlugQueryResult>
    {
        public string Slug { get; set; }
        public GetProductBySlugQuery(string slug)
        {
            Slug = slug;
        }
    }
}
