using AutoMapper;
using Product.Application.Features.Commands.ProductCommands;
using Product.Application.Features.Results.ProductResult;
using System;
using System.Collections.Generic;
using System.Text;
using ProductEntity = Product.Domain.Entities.Product;

namespace Product.Application.Mapping.Product
{
    public class ProductMapping : Profile
    {
        public ProductMapping()
        {
            CreateMap<ProductEntity, GetProductQueryResult>()
               .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : "kategorisiz."));

            CreateMap<ProductEntity, GetProductByIdQueryResult>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : "kategorisiz."));

            CreateMap<ProductEntity, GetProductBySlugQueryResult>()
             .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : "kategorisiz."));

            CreateMap<UpdateProductCommand, ProductEntity>()
           .ForMember(dest => dest.Id, opt => opt.Ignore()) 
           .ForMember(dest => dest.Slug, opt => opt.Ignore()) 
           .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());

            CreateMap<CreateProductCommand, ProductEntity>();
          
        }
    }
}
