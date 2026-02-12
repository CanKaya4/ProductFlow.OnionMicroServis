using AutoMapper;
using MassTransit;
using MediatR;
using Product.Application.Common;
using Product.Application.Common.Events;
using Product.Application.Features.Commands.CategoryCommands;
using Product.Domain.Entities;
using Product.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Handlers.CategoryHandlers.Write
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IPublishEndpoint _publishEndpoint;

        public CreateCategoryCommandHandler(IUnitOfWork uow, IMapper mapper, IPublishEndpoint publishEndpoint)
        {
            _uow = uow;
            _mapper = mapper;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<Result<Guid>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = _mapper.Map<Category>(request);
            await _uow.Categories.AddAsync(category);
            await _uow.SaveChangesAsync();

            var categoryCreatedEvent = new CategoryCreatedEvent
            {
                Id = category.Id,
                Name = category.Name
            };

            await _publishEndpoint.Publish(categoryCreatedEvent, cancellationToken);
            return Result<Guid>.Success(category.Id, "Kategori başarıyla oluşturuldu.");
        }
    }
}
