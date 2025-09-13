using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonLayer.Entities;
using DataAccessLayer.Respository;

namespace BusinessLayer
{
    internal class TardemarkService
    {
        private readonly TrademarkRepository _trademarkRepository;

        public TardemarkService()
        {
            _trademarkRepository = new TrademarkRepository();
        }
        public DataTable GetTrademark()
        {
            return _trademarkRepository.GetTrademark();
        }

        public void AddTrademark(Trademark trademark)
        {
            _trademarkRepository.AddTrademark(trademark);
        }

        public void UpdateTrademark(Trademark trademark)
        {
            _trademarkRepository.UpdateTrademark(trademark);
        }

        public void DeleteTrademark(int id)
        {
            _trademarkRepository.DeleteProveedores(id);
        }
    }
}
