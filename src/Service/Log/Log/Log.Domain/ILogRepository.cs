using Log.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Log.Domain
{
    public interface ILogRepository
    {
        Task CreateLogAsync(ProductLog log);
    }
}
