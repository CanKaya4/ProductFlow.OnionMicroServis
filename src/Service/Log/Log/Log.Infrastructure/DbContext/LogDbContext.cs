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
            var connStr = configuration.GetConnectionString("MongoConnection");
            var dbName = configuration["MongoDatabaseName"]; 

            if (string.IsNullOrEmpty(connStr))
                throw new Exception("MongoDB ConnectionString bulunamadı! Lütfen environment değişkenlerini kontrol edin.");

            var client = new MongoClient(connStr);
            _database = client.GetDatabase(dbName ?? "LogDb");
        }
        public IMongoCollection<ProductLog> ProductLogs => _database.GetCollection<ProductLog>("ProductLogs");
        public IMongoCollection<CategoryLog> CategoryLogs => _database.GetCollection<CategoryLog>("CategoryLogs");
        public IMongoCollection<BsonDocument> ApplicationLogs => _database.GetCollection<BsonDocument>("ApplicationLogs");
    }
}
