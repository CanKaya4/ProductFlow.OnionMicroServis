using MediatR;
using Product.Application.Features.Results.CategoryResult;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Queries.CategoryQueries
{
    public class GetCategoryQuery : IRequest<List<GetCategoryQueryResult>>
    {
    }
}
