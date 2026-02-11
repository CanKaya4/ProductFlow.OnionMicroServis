using Log.Domain.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Log.Infrastructure.DbContext
{
    public class LogDbContext
    {
        private readonly IMongoDatabase _database;
        public LogDbContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration.GetConnectionString("MongoConnection"));
            _database = client.GetDatabase(configuration.GetValue<string>("MongoDatabaseName"));
        }
        public IMongoCollection<ProductLog> ProductLogs => _database.GetCollection<ProductLog>("ProductLogs");
        public IMongoCollection<CategoryLog> CategoryLogs => _database.GetCollection<CategoryLog>("CategoryLogs");
        public IMongoCollection<BsonDocument> ApplicationLogs => _database.GetCollection<BsonDocument>("ApplicationLogs");
    }
}
