using FluentValidation;
using Product.Application.Features.Commands.ProductCommands;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Validators.Product
{
    public class ProductAddValidator : AbstractValidator<CreateProductCommand>
    {
        public ProductAddValidator()
        {
            RuleFor(p => p.Name).NotEmpty().WithMessage("Ürün adı boş geçilemez.").MaximumLength(150).WithMessage("Ürün adı en fazla 150 karakter olabilir.");
            RuleFor(p => p.ProductionCode).NotEmpty().WithMessage("Ürün Kodu boş geçilemez.").MaximumLength(50).WithMessage("Ürün Kodu en fazla 150 karakter olabilir.");
            RuleFor(p => p.Price).GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");
            RuleFor(p => p.CategoryId).NotEmpty().WithMessage("Kategorisi Boş Olamaz");
        }
    }
}
