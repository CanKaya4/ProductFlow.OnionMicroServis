using Log.Domain;
using Log.Domain.Entities;
using Log.Domain.Enums;
using MassTransit;
using Microsoft.Extensions.Logging;
using Product.Application.Common.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Log.Application.Consumers
{
    public class CategoryCreatedEventConsumer : IConsumer<CategoryCreatedEvent>
    {
        private readonly ILogRepository _logRepository;

        public CategoryCreatedEventConsumer(ILogRepository logRepository)
        {
            _logRepository = logRepository;
        }

        public async Task Consume(ConsumeContext<CategoryCreatedEvent> context)
        {
            var message = context.Message;

            var log = new CategoryLog 
            {
                CategoryId = message.Id, 
                CategoryName = message.Name, 
                Action = "Kategori Eklendi",
                LogDate = DateTime.UtcNow,
                LogLevel = Log.Domain.Enums.LogLevel.Information.ToString(),
                Message = $"{message.Name} isimli yeni kategori sistem tarafından oluşturuldu.",

            };

            await _logRepository.CreateCategoryLogAsync(log);
            Console.WriteLine($"[LOG] Kategori eklendi: {message.Name} (ID: {message.Id})");
        }
    }
}
