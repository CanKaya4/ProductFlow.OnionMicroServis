using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Domain.Common.Events
{
    public class ProductCreationFailedEvent
    {
        public Guid ProductId { get; set; }
        public string Reason { get; set; }
    }
}
