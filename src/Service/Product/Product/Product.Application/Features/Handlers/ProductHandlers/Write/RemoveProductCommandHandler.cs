using MediatR;
using Product.Application.Features.Commands.ProductCommands;
using Product.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Handlers.ProductHandlers.Write
{
    public class RemoveProductCommandHandler : IRequestHandler<RemoveProductCommand>
    {
        private readonly IUnitOfWork _uow;

        public RemoveProductCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(RemoveProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _uow.Products.GetByIdAsync(request.Id);
            if (product == null)
                throw new Exception("Silinecek Ürün Bulunamadı : " + request.Id);

            await _uow.Products.DeleteAsync(product);
            await _uow.SaveChangesAsync();  
        }
    }
}
