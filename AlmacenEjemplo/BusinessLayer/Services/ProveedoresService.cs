using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonLayer.Entities;

namespace BusinessLayer.Services
{
    public class ProveedoresService
    {
        public ProveedoresService _proveedoresService;

        public ProveedoresService()
        {
            _proveedoresService = new ProveedoresService();
        }

        public DataTable GetProveedore()
        {
            return _proveedoresService.GetProveedore(); 
        }

        public void AddProveedores(Proveedores proveedores)
        {
            _proveedoresService.AddProveedores(proveedores);
        }

        public void UpdateProveedores(Proveedores proveedores)
        {
            _proveedoresService.UpdateProveedores(proveedores);
        }

        public void DeleteProveedores(int id)
        {
            _proveedoresService.DeleteProveedores(id);
        }
    }
}
