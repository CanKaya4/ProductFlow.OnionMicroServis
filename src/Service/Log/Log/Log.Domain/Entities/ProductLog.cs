using Log.Domain.BaseEntity;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Log.Domain.Entities
{
    public class ProductLog : BaseLog
    {
        public Guid? ProductId { get; set; }
        public string ProductName { get; set; }
    }
}
