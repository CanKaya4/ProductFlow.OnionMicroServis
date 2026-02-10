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
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, GetProductByIdQueryResult>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetProductByIdQueryHandler(IMapper mapper, IUnitOfWork uow)
        {
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<GetProductByIdQueryResult> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var value = await _uow.Products.GetByIdAsync(request.Id);
            if (value == null)
                throw new Exception("Ürün Bulunamadı. " + request.Id);

            var result = _mapper.Map<GetProductByIdQueryResult>(value);

            return result;
        }
    }
}
