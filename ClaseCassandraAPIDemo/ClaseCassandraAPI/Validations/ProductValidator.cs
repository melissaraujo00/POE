using ClaseCassandraAPI.Models;
using FluentValidation;

namespace ClaseCassandraAPI.Validations
{
    public class ProductValidator : AbstractValidator<Product>
    {

        public ProductValidator() 
        {
            RuleFor(product => product.Name)
                .NotEmpty()
                .WithMessage("El nombre del producto es obigatorio")
                .MinimumLength(3)
                .WithMessage("Debe de contener minimo 3 caracteres");

            RuleFor(product => product.Quantity)
                .NotEmpty()
                .WithMessage("La cantidad es obligatoria")
                .GreaterThanOrEqualTo(0)
                .WithMessage("No puede ser una cantidad negativa");

            RuleFor(product => product.Price)
                .NotEmpty()
                .WithMessage("El precio es obligatorio")
                .GreaterThanOrEqualTo(1)
                .WithMessage("Precio minimo 1");

        }
    }
}
