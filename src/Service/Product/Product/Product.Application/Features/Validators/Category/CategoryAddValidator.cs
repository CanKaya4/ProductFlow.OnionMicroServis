using FluentValidation;
using Product.Application.Features.Commands.CategoryCommands;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Validators.Category
{
    public class CategoryAddValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CategoryAddValidator()
        {
            RuleFor(p => p.Name).NotEmpty().WithMessage("Kategori adı boş geçilemez.").MaximumLength(150).WithMessage("Kategori adı en fazla 150 karakter olabilir.");
        }
    }
}
