using Log.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Log.Domain
{
    public interface ILogRepository
    {
        Task CreateProductLogAsync(ProductLog log);
        Task CreateCategoryLogAsync(CategoryLog log);
    }
}
