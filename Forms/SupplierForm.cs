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
    public partial class SupplierForm : Form
    {
        public SupplierForm()
        {
            InitializeComponent();
        }


        private void SupplierForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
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

        private async void btnInventory_Click(object sender, EventArgs e)
        {
            InventoryForm inventory = new InventoryForm();
            inventory.StartPosition = FormStartPosition.Manual;
            inventory.Location = this.Location;
            inventory.Show();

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

        public void LoadSuppliers()
        {
            try
            {
                // Load data into DataGridView
                AppDb.Instance.Table(
                    "SELECT Supplier_ID, Supplier_Name, Address, Contact_Number FROM Suppliers ORDER BY Supplier_ID ASC",
                    dgvSupplier,
                    header: new[] { "Supplier ID", "Supplier Name", "Address", "Contact Number" }
                );

                // Hide primary key column if needed
                if (dgvSupplier.Columns["Supplier_ID"] != null)
                    dgvSupplier.Columns["Supplier_ID"].Visible = false;

                dgvSupplier.BackgroundColor = Color.White;
                dgvSupplier.DefaultCellStyle.BackColor = Color.White;
                dgvSupplier.DefaultCellStyle.ForeColor = Color.Black;
                dgvSupplier.DefaultCellStyle.SelectionBackColor = Color.White;
                dgvSupplier.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvSupplier.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // center cell content

                dgvSupplier.EnableHeadersVisualStyles = false; // disables system theme override
                dgvSupplier.ColumnHeadersDefaultCellStyle.BackColor = Color.Black; // black header
                dgvSupplier.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; // white text
                dgvSupplier.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                dgvSupplier.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // center header text

                dgvSupplier.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                dgvSupplier.ColumnHeadersHeight = 50;
                dgvSupplier.RowHeadersVisible = false;
                dgvSupplier.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
                dgvSupplier.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
                dgvSupplier.RowsDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                dgvSupplier.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvSupplier.GridColor = Color.White;
                dgvSupplier.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvSupplier.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvSupplier.MultiSelect = false;
                dgvSupplier.AllowUserToAddRows = false;
                dgvSupplier.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvSupplier_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Restail_POS.Forms.AddSupplier addForm = new Restail_POS.Forms.AddSupplier(this);
            addForm.StartPosition = FormStartPosition.CenterScreen;
            addForm.Show();
        }
    }
}
