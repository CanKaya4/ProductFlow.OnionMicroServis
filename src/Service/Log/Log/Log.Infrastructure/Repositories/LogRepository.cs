using Log.Domain;
using Log.Domain.Entities;
using Log.Infrastructure.DbContext;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Log.Infrastructure.Repositories
{
    public class LogRepository : ILogRepository
    {
        private readonly LogDbContext _context;

        public LogRepository(LogDbContext context)
        {
            _context = context;
        }


        public async Task CreateProductLogAsync(ProductLog log)
        {
            await _context.ProductLogs.InsertOneAsync(log);
        }
        public async Task CreateCategoryLogAsync(CategoryLog log)
        {
            await _context.CategoryLogs.InsertOneAsync(log);
        }

        public async Task<List<ProductLog>> GetProductLogsAsync()
        {
            return await _context.ProductLogs.Find(_ => true).ToListAsync();
        }

        public async Task<List<CategoryLog>> GetCategoryLogsAsync()
        {
            return await _context.CategoryLogs.Find(_ => true).ToListAsync();
        }
        public async Task<List<BsonDocument>> GetApplicationLogsAsync()
        {

            return await _context.ApplicationLogs.Find(_ => true)
             .SortByDescending(x => x["Timestamp"])
             .Limit(100)
             .ToListAsync();
        }
    }
}
