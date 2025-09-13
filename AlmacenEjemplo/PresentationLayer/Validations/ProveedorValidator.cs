using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonLayer.Entities;
using FluentValidation;

namespace PresentationLayer.Validations
{
    public class ProveedorValidator : AbstractValidator<Proveedores>
    {
        public ProveedorValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(proveedores => proveedores.nameProveedor)
                .NotEmpty().WithMessage("El nombre el proveedor no debe ir vacio")
                .Length(5, 50).WithMessage("El nombre debe ser mayor a 5 y menor a 50 letras")
                .Matches(@"^[a-zA-Z\s]+$").WithMessage("El nombre solo debe contener letras y espacios");

            RuleFor(proveedores => proveedores.telefono)
                .NotEmpty().WithMessage("El número de teléfono no debe ir vacío")
                .Matches(@"^\d+$").WithMessage("El número de teléfono solo debe contener dígitos.");

            RuleFor(proveedores => proveedores.direccion)
                .NotEmpty().WithMessage("La direccion no debe ir vacio")
                .Length(5, 50).WithMessage("La direccion debe ser mayor a 5 y menor a 50 letras")

        }
    }
}
