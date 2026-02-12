using AutoMapper;
using Product.Application.Features.Commands.CategoryCommands;
using Product.Application.Features.Results.CategoryResult;
using System;
using System.Collections.Generic;
using System.Text;
using CategoryEntity = Product.Domain.Entities.Category;

namespace Product.Application.Mapping.Category
{
    public class CategoryMapping : Profile
    {
        public CategoryMapping()
        {
            CreateMap<CategoryEntity, GetCategoryQueryResult>().ReverseMap();
            CreateMap<CategoryEntity, GetCategoryByIdQueryResult>().ReverseMap();

            CreateMap<CategoryEntity, CreateCategoryCommand>().ReverseMap() ;
            CreateMap<CategoryEntity, UpdateCategoryCommand>().ReverseMap();
        }
    }
}
