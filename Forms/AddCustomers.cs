using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restail_POS.Forms
{
    public partial class AddCustomers : Form
    {
        private CustomerForm parentForm;
        public AddCustomers(CustomerForm parent)
        {
            InitializeComponent();
            parentForm = parent;
            this.Load += AddCustomers_Load;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Customer name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var customerData = new
            {
                Customer_Name = txtCustomerName.Text,
                Contact_Number = txtPhone.Text,
                Address = txtAddress.Text
            };

            try
            {
                bool success = AppDb.Instance.Save("Customers", customerData);

                if (success)
                {
                    MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    parentForm?.LoadCustomers();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to add customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddCustomers_Load(object sender, EventArgs e)
        {
            int radius = 20;
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();

            path.AddArc(0, 0, radius, radius, 180, 90);                   
            path.AddArc(this.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(this.Width - radius, this.Height - radius, radius, radius, 0, 90); 
            path.AddArc(0, this.Height - radius, radius, radius, 90, 90);  

            path.CloseFigure();
            this.Region = new Region(path);
        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
