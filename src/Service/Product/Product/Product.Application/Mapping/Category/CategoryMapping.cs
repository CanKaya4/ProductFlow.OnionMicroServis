using AutoMapper;
using CategoryEntity = Product.Domain.Entities.Category;
using System;
using System.Collections.Generic;
using System.Text;
using Product.Application.Features.Results.CategoryResult;

namespace Product.Application.Mapping.Category
{
    public class CategoryMapping : Profile
    {
        public CategoryMapping()
        {
            CreateMap<CategoryEntity, GetCategoryQueryResult>().ReverseMap();
            CreateMap<CategoryEntity, GetCategoryByIdQueryResult>().ReverseMap();
        }
    }
}
