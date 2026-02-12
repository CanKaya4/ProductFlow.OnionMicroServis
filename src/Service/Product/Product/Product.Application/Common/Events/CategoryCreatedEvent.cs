using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Common.Events
{
    public record CategoryCreatedEvent
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
    }
}
