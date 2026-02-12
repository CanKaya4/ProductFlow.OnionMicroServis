using MassTransit;
using Product.Domain.Common.Events;
using Product.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Infrastructure.Messaging.Consumers
{
    public class ProductCreationFailedEventConsumer : IConsumer<ProductCreationFailedEvent>
    {
        private readonly IUnitOfWork _uow;

        public ProductCreationFailedEventConsumer(IUnitOfWork uow) => _uow = uow;

        public async Task Consume(ConsumeContext<ProductCreationFailedEvent> context)
        {
            var product = await _uow.Products.GetByIdAsync(context.Message.ProductId);
            if (product != null)
            {
                await _uow.Products.DeleteAsync(product);
                await _uow.SaveChangesAsync();
            }
        }
    }
}
