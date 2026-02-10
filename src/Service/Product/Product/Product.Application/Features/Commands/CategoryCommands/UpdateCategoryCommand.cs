using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Commands.CategoryCommands
{
    public class UpdateCategoryCommand : IRequest
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
