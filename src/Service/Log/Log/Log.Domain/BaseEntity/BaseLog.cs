using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Log.Domain.BaseEntity
{
    public class BaseLog
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Action { get; set; }
        public string LogLevel { get; set; }
        public string Message { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)] 
        public DateTime LogDate { get; set; } = DateTime.UtcNow;
    }
}
