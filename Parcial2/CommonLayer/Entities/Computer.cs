using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLayer.Entities
{
    public class Computer
    {
        public int idComputer {  get; set; }
        public string model {  get; set; }
        public string ramMemory { get; set; }
        public string processor { get; set; }
        public int idSupplier { get; set; }
    }
}
