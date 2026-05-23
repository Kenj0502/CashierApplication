using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ItemNamespace;

namespace CashierApplication
{
    public partial class frmPurchaseDiscountedItem : Form
    {
        private DiscountedItem currentItem;
        public frmPurchaseDiscountedItem()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtItem.Text;
                double price = Convert.ToDouble(txtPrice.Text);
                double discount = Convert.ToDouble(txtDiscount.Text);
                int quantity = Convert.ToInt32(txtQuantity.Text);

                currentItem = new DiscountedItem(name, price, quantity, discount);

                double totalAmount = currentItem.getTotalPrice();
                lblTotalAmount.Text = totalAmount.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers for Price, Discount, and Quantity.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentItem != null)
                {
                    double payment = Convert.ToDouble(txtPayment.Text);

                    currentItem.setPayment(payment);
                    double change = currentItem.getChange();

                    lblChange.Text = change.ToString("F2");

                    MessageBox.Show("Payment successful!\n\nChange to give: " + change.ToString("F2"), "Transaction Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Please compute the total amount first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid number for Payment.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearFields()
        {
            txtItem.Clear();
            txtPrice.Clear();
            txtDiscount.Clear();
            txtQuantity.Clear();
            txtPayment.Clear();

            lblTotalAmount.Text = "0.00";
            lblChange.Text = "0.00";

            currentItem = null;

            txtItem.Focus();
        }
    }
}
