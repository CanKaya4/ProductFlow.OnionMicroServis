using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Commands.CategoryCommands
{
    public class CreateCategoryCommand : IRequest
    {
        public string Name { get; set; }
    }
}
