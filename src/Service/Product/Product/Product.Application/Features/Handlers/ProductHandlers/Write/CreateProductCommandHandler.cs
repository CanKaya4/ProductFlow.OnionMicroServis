using AutoMapper;
using MediatR;
using Product.Application.Features.Commands.ProductCommands;
using Product.Domain.Helper;
using Product.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using ProductEntity = Product.Domain.Entities.Product;

namespace Product.Application.Features.Handlers.ProductHandlers.Write
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public CreateProductCommandHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = _mapper.Map<ProductEntity>(request);
            product.Slug = request.Name.ToSlug();
            product.CreatedDate = DateTime.UtcNow;

            await _uow.Products.AddAsync(product);
            await _uow.SaveChangesAsync();
        }
    }
}
