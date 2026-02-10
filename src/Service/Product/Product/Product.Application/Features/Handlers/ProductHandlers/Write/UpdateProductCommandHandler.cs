using AutoMapper;
using MediatR;
using Product.Application.Features.Commands.ProductCommands;
using Product.Domain.Helper;
using Product.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Handlers.ProductHandlers.Write
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public UpdateProductCommandHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _uow.Products.GetByIdAsync(request.Id);
            if (product == null)
                throw new Exception("Güncellenecek ürün bulunamadı " + request.Id);

            _mapper.Map(request, product);
            product.Slug = request.Name.ToSlug();


            await _uow.Products.UpdateAsync(product);
            await _uow.SaveChangesAsync();
        }
    }
}
