using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonLayer.Entities;
using FluentValidation;

namespace PresentationLayer.Validations
{
    public class CategoryValidator : AbstractValidator<Category>
    {
        public CategoryValidator() 
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(category => category.nameCategory)
                .NotEmpty().WithMessage("El nombre no puede estar vacio")
                .MinimumLength(3).WithMessage("El nombre debe contener minimo 3 letras")
                .MaximumLength(100).WithMessage("El nombre no puede tener mas de 100 letras");

            RuleFor(category => category.description)
                .NotEmpty().WithMessage("La descripcion no puede estar vacia")
                .Length(3, 100).WithMessage("descripcion debe contener entre 3 y 100 letras");
        }
    }
}
