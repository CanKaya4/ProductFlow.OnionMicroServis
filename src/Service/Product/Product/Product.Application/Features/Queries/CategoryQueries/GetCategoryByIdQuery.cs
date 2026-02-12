using MediatR;
using Product.Application.Features.Results.CategoryResult;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Queries.CategoryQueries
{
    public class GetCategoryByIdQuery : IRequest<GetCategoryByIdQueryResult>
    {
        public Guid Id { get; set; }
        public GetCategoryByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
