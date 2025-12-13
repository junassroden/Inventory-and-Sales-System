using Restail_POS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restail_POS
{
    public partial class InventoryForm : Form
    {

        public InventoryForm()
        {
            InitializeComponent();
            this.Load += InventoryForm_Load;
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        public void LoadProducts()
        {
            try
            {
                AppDb.Instance.Table(
                    @"SELECT p.Product_ID, p.Product_Name, p.Category, p.Price, p.Quantity, p.Min_Level, 
          p.DateAdded, s.Supplier_Name
          FROM Products p
          LEFT JOIN Suppliers s ON p.Supplier_ID = s.Supplier_ID
          ORDER BY p.Product_ID ASC",
                    dgvProducts,
                    header: new[] { "Product ID", "Product Name", "Category", "Price", "Quantity", "Minimum Level", "Date Added", "Supplier" }
                );

                // Hide primary key
                if (dgvProducts.Columns["Product_ID"] != null)
                    dgvProducts.Columns["Product_ID"].Visible = false;

                // Column headers style
                dgvProducts.EnableHeadersVisualStyles = false;
                dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                dgvProducts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                dgvProducts.ColumnHeadersHeight = 50;

                // General cell style
                dgvProducts.BackgroundColor = Color.White;
                dgvProducts.DefaultCellStyle.BackColor = Color.White;
                dgvProducts.DefaultCellStyle.ForeColor = Color.Black;
                dgvProducts.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
                dgvProducts.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvProducts.RowsDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);

                dgvProducts.RowHeadersVisible = false;
                dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvProducts.GridColor = Color.White;
                dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvProducts.MultiSelect = false;
                dgvProducts.AllowUserToAddRows = false;

                dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
                dgvProducts.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

                // Align columns
                foreach (DataGridViewColumn col in dgvProducts.Columns)
                {
                    if (col.Name == "Price" || col.Name == "Quantity" || col.Name == "Min_Level")
                    {
                        // Numeric columns → right-aligned
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    else
                    {
                        // Other columns → center-aligned
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }

                dgvProducts.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private async void btnDashboard_Click(object sender, EventArgs e)
        {
            MainForm dashboard = new MainForm();
            dashboard.StartPosition = FormStartPosition.Manual;
            dashboard.Location = this.Location;
            dashboard.Show();

            await Task.Delay(200);
            this.Hide();
        }

        private async void btnSales_Click(object sender, EventArgs e)
        {

            PointofSale sale = new PointofSale();
            sale.StartPosition = FormStartPosition.Manual;
            sale.Location = this.Location;
            sale.Show();

            await Task.Delay(200);
            this.Hide();
        }

        private async void btnCustomers_Click(object sender, EventArgs e)
        {
            CustomerForm customers = new CustomerForm();
            customers.StartPosition = FormStartPosition.Manual;
            customers.Location = this.Location;
            customers.Show();

            await Task.Delay(200);
            this.Hide();
        }

        private async void btnSuppliers_Click(object sender, EventArgs e)
        {
            SupplierForm suppliers = new SupplierForm();
            suppliers.StartPosition = FormStartPosition.Manual;
            suppliers.Location = this.Location;
            suppliers.Show();

            await Task.Delay(200);
            this.Hide();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Restail_POS.Forms.AddInventory addForm = new Restail_POS.Forms.AddInventory(this); // pass "this"
            addForm.StartPosition = FormStartPosition.CenterScreen;
            addForm.Show();
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
