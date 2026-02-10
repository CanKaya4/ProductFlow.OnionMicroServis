using AutoMapper;
using MediatR;
using Product.Application.Features.Queries.CategoryQueries;
using Product.Application.Features.Results.CategoryResult;
using Product.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Handlers.CategoryHandlers.Read
{
    public class GetCategoryByQueryHandler : IRequestHandler<GetCategoryQuery, List<GetCategoryQueryResult>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetCategoryByQueryHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<List<GetCategoryQueryResult>> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
        {
            var categories = await _uow.Categories.GetAllAsync();
            var result = _mapper.Map<List<GetCategoryQueryResult>>(categories);

            return result;
        }
    }
}
