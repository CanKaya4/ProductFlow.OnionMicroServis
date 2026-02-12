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
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public UpdateCategoryCommandHandler(IMapper mapper, IUnitOfWork uow)
        {
            _mapper = mapper;
            _uow = uow;
        }

        public async Task Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _uow.Categories.GetByIdAsync(request.Id);
            if (category == null)
                throw new Exception("Güncellenecek Ürün Bulunamadı");

            _mapper.Map(request, category);

            await _uow.Categories.UpdateAsync(category);
            await _uow.SaveChangesAsync();
        }
    }
}
