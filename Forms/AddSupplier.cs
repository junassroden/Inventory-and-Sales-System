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
    public partial class AddSupplier : Form
    {
        private SupplierForm parentForm;
        public AddSupplier(SupplierForm parent)
        {
            InitializeComponent();
            parentForm = parent; 
            this.Load += AddSupplier_Load;
        }

        private void AddSupplier_Load(object sender, EventArgs e)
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                MessageBox.Show("Supplier name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var supplierData = new
            {
                Supplier_Name = txtSupplierName.Text,
                Address = txtAddress.Text,
                Contact_Number = txtPhone.Text
            };

            try
            {
                bool success = AppDb.Instance.Save("Suppliers", supplierData);

                if (success)
                {
                    MessageBox.Show("Supplier added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    parentForm?.LoadSuppliers();
                    this.Close(); 
                }
                else
                {
                    MessageBox.Show("Failed to add supplier.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
