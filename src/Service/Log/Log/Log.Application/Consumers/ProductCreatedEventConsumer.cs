using Log.Domain;
using Log.Domain.Entities;
using MassTransit;
using Product.Application.Common.Events;
using Product.Domain.Common.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Log.Application.Consumers
{
    public class ProductCreatedEventConsumer : IConsumer<ProductCreatedEvent>
    {
        private readonly ILogRepository _logRepository;

        public ProductCreatedEventConsumer(ILogRepository logRepository)
        {
            _logRepository = logRepository;
        }

        public async Task  Consume(ConsumeContext<ProductCreatedEvent> context)
        {
            try
            {
                var message = context.Message;

                var logEntry = new ProductLog
                {
                    ProductId = message.Id,
                    ProductName = message.Name,
                    Action = "Yeni Ürün Eklendi",
                    LogLevel = Log.Domain.Enums.LogLevel.Information.ToString(),
                    Message = $"{message.Name} isimli yeni ürün sistem tarafından oluşturuldu.",
                    LogDate = DateTime.UtcNow
                };

                await _logRepository.CreateProductLogAsync(logEntry);
            }
            catch(Exception)
            {
                await context.Publish(new ProductCreationFailedEvent
                {
                    ProductId = context.Message.Id,
                    Reason = "Log servisi MongoDB kaydı başarısız oldu."
                });
                throw;
            }
        }
    }
}
