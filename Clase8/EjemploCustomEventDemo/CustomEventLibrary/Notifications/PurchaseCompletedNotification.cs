using CustomEventLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomEventLibrary.Notifications
{
    public class PurchaseCompletedNotification
    {
        public event EventHandler<Customer> PurchaseCompleted;

        public void CompletePurchase(Customer customer)
        {
            OnPurchaseCompleted(customer);
        }

        protected virtual void OnPurchaseCompleted(Customer customer)
        {
            PurchaseCompleted?.Invoke(this, customer);
        }
    }

}
