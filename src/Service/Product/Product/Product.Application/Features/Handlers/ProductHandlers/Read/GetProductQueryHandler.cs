using AutoMapper;
using MediatR;
using Product.Application.Features.Queries.ProductQueries;
using Product.Application.Features.Results.ProductResult;
using Product.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using ProductEntity = Product.Domain.Entities.Product;

namespace Product.Application.Features.Handlers.ProductHandlers.Read
{
    public class GetProductQueryHandler : IRequestHandler<GetProductQuery, List<GetProductQueryResult>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetProductQueryHandler(IMapper mapper, IUnitOfWork uow)
        {
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<List<GetProductQueryResult>> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<ProductEntity, bool>> filter = p =>
               (!request.MinPrice.HasValue || p.Price >= request.MinPrice.Value) &&
               (!request.MaxPrice.HasValue || p.Price <= request.MaxPrice.Value) &&
               (!request.CategoryId.HasValue || p.CategoryId == request.CategoryId.Value);

            var product = await _uow.Products.GetAsync(filter,orderBy:q=>q.OrderBy(p=>p.Price),skip:(request.PageNumber - 1) * request.PageSize,take:request.PageSize,includes:p=>p.Category);

            var result = _mapper.Map<List<GetProductQueryResult>>(product);

            return result;

        }
    }
}
