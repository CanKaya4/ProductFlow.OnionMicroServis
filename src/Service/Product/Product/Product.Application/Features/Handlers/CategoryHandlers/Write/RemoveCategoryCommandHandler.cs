using AutoMapper;
using MediatR;
using Product.Application.Features.Commands.CategoryCommands;
using Product.Domain.Entities;
using Product.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Handlers.CategoryHandlers.Write
{
    public class RemoveCategoryCommandHandler : IRequestHandler<RemoveCategoryCommand>
    {
        private readonly IUnitOfWork _uow;

        public RemoveCategoryCommandHandler( IUnitOfWork uow)
        {
         
            _uow = uow;
        }

        public async Task Handle(RemoveCategoryCommand request, CancellationToken cancellationToken)
        {
            var value = await _uow.Categories.GetByIdAsync(request.Id);
            if (value == null)
                throw new Exception("Silinecek Kategori Bulunamadı");
            await _uow.Categories.DeleteAsync(value);
            await _uow.SaveChangesAsync();
        }
    }
}
