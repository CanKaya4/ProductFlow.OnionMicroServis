using MediatR;
using Product.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Commands.CategoryCommands
{
    public class CreateCategoryCommand : IRequest<Result<Guid>>
    {
        public string Name { get; set; }
    }
}
