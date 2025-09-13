using CustomEventLibrary.Models;
using CustomEventLibrary.Notifications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjemploCustomEventUI
{
    public partial class CheckoutForm : Form
    {
        private PurchaseCompletedNotification _purchaseNotificationHandler;

        public CheckoutForm()
        {
            InitializeComponent();
            _purchaseNotificationHandler = new PurchaseCompletedNotification();
            _purchaseNotificationHandler.PurchaseCompleted += OnPurchaseCompleted;
        }

        private void OnPurchaseCompleted(object sender, Customer customer)
        {
            SendEmailNotification(customer);
        }

        private void SendEmailNotification(Customer customer)
        {
            string subject = "Compra completada";

            string body = $"Estimado {customer.Name} su compra se ha completado exitosamente" +
                $"\n\n. Su compra deberia llegar a la siguiente dirección {customer.Address}" +
                $" Ciudad: {customer.City} Pais: {customer.Country}" +
                $"\n\nEn caso de no haber sido usted por favor reporte el caso con su banco" +
                $"\n\nSaludos";

            MessageBox.Show($"Para: {customer.Email}\n\n Asunto: {subject}\n\n{body}");
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.Name = nameTextBox.Text;
            customer.Email = emailTextBox.Text;
            customer.Address = addressTextBox.Text;
            customer.City = cityTextBox.Text;
            customer.Country = countryTextBox.Text;

            _purchaseNotificationHandler.CompletePurchase(customer);
        }
    }
}
