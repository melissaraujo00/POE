using System.Drawing.Printing;

using BankAccountLibrary;

namespace BankAccountUI
{
    public partial class MainForm : Form

    {
        private BankAccount _bankAccount;
        public MainForm()
        {
            _bankAccount = new BankAccount("12213424", "Juan Perez", 100);
            InitializeComponent();
        }

        private void getBalanceButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"El Saldo de la cuenta es {_bankAccount.GetBalance()}");
        }

        private void saveDespositButton_Click(object sender, EventArgs e)
        {
            decimal amount = Convert.ToDecimal(depositTextBox.Text);
            _bankAccount.MakeDeposit(amount);
            MessageBox.Show($"El Saldo de la cuenta es {_bankAccount.GetBalance()}");

        }
    }
}
