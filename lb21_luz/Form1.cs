using lb21_luz;
using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace lb21_luz
{
    public partial class Form1 : Form
    {
        BankAccount myAccount;

        public Form1()
        {
            InitializeComponent();
            myAccount = new BankAccount();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            myAccount.accountNumber = txtName.Text;
            UpdateStatus();
            MessageBox.Show($"Счет №{myAccount.accountNumber} активирован");
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtAmount.Text, out double amount))
            {
                myAccount.Deposit(amount);
                UpdateStatus();
            }
            else
            {
                MessageBox.Show("Введите корректную сумму");
            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtAmount.Text, out double amount))
            {
                myAccount.Withdraw(amount);
                UpdateStatus();
            }
            else
            {
                MessageBox.Show("Введите корректную сумму");
            }
        }

        private void UpdateStatus()
        {
            lblStatus.Text = $"Счет: {myAccount.accountNumber}\nБаланс: {myAccount.balance}";
        }
    }
}
