using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosAutmovilLibrary
{
    public  class DatosAutomovil
    {
        public string Nombre {  get; set; }
        public double Precio { get; set; }

        public  Marca Marca { get; set; }
        public string Tipo { get; set; }
        public int Year { get; set; }
        public string Color { get; set; }

        public override string ToString() {
            return $"nombre: {Nombre}  Precio $:{Precio} Marca: {Marca.MarcaAutomovil} Tipo: {Tipo} Año: {Year} Color: {Color}";
        }

    }
}
