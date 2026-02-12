using AutoMapper;
using MediatR;
using Product.Application.Features.Queries.ProductQueries;
using Product.Application.Features.Results.ProductResult;
using Product.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Handlers.ProductHandlers.Read
{
    public class GetProductBySlugQueryHandler : IRequestHandler<GetProductBySlugQuery, GetProductBySlugQueryResult>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetProductBySlugQueryHandler(IMapper mapper, IUnitOfWork uow)
        {
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<GetProductBySlugQueryResult> Handle(GetProductBySlugQuery request, CancellationToken cancellationToken)
        {
            var value = await _uow.Products.GetBySlugAsync(request.Slug, c => c.Category);
            if (value == null)
                throw new Exception("Ürün Bulunamadı : " + request.Slug);

            var result = _mapper.Map<GetProductBySlugQueryResult>(value);

            return result;
        }
    }
}
