using Log.Domain.BaseEntity;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Log.Domain.Entities
{
    public class CategoryLog : BaseLog
    {
        public Guid? CategoryId { get; set; }
        public string CategoryName { get; set; }
    }
}
