using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonLayer.Entities;
using DataAccessLayer.Repository;

namespace BusinessLayer.Service
{
    public class TrademarkService
    {
        private readonly TrademarkRepository _trademarkRepository;

        TrademarkService()
        {
            _trademarkRepository = new TrademarkService();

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

        public void DeleteTrademark(Trademark trademark)
        {
            _trademarkRepository.DeleteTrademark(trademark);
        }
    }
}
