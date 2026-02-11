using AutoMapper;
using MassTransit;
using MediatR;
using Product.Application.Common;
using Product.Application.Common.Events;
using Product.Application.Features.Commands.ProductCommands;
using Product.Domain.Helper;
using Product.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using ProductEntity = Product.Domain.Entities.Product;

namespace Product.Application.Features.Handlers.ProductHandlers.Write
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IPublishEndpoint _publishEndpoint;

        public CreateProductCommandHandler(IUnitOfWork uow, IMapper mapper, IPublishEndpoint publishEndpoint)
        {
            _uow = uow;
            _mapper = mapper;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = _mapper.Map<ProductEntity>(request);
            product.Slug = request.Name.ToSlug();
            product.CreatedDate = DateTime.UtcNow;

            await _uow.Products.AddAsync(product);
            await _uow.SaveChangesAsync();

            await _publishEndpoint.Publish(new ProductCreatedEvent
            {
                Id = product.Id,
                Name = product.Name,
                ProductionCode = product.ProductCode,
                Price = product.Price
            }, cancellationToken);

            return Result<Guid>.Success(product.Id);
        }
    }
}
