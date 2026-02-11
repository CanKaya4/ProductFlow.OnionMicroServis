using Log.Domain;
using Log.Domain.Entities;
using Log.Infrastructure.DbContext;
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
        

        public async Task CreateLogAsync(ProductLog log)
        {
            await _context.ProductLogs.InsertOneAsync(log);
        }

    }
}
