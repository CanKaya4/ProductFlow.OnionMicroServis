using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Common.Events
{
    public record ProductCreatedEvent
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public string ProductionCode { get; init; }
        public decimal Price { get; init; }
        public DateTime CreatedDate { get; init; } = DateTime.UtcNow;
    }
}
