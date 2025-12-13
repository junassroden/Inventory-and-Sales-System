using Restail_POS;
using Restail_POS.Forms;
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
    public partial class CustomerForm : Form
    {

        public CustomerForm()
        {
            InitializeComponent();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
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

        private async void btnSuppliers_Click(object sender, EventArgs e)
        {
            SupplierForm suppliers = new SupplierForm();
            suppliers.StartPosition = FormStartPosition.Manual;
            suppliers.Location = this.Location;
            suppliers.Show();

            await Task.Delay(200);
            this.Hide();
        }

        public void LoadCustomers()
        {
            try
            {
                AppDb.Instance.Table(
                    "SELECT Customer_ID, Customer_Name, Contact_Number, Address FROM Customers ORDER BY Customer_ID ASC",
                    dgvCustomer,
                    header: new[] { "Customer ID", "Customer Name", "Contact Number", "Address" }
                );
                if (dgvCustomer.Columns["Customer_ID"] != null)
                    dgvCustomer.Columns["Customer_ID"].Visible = false;
                dgvCustomer.BackgroundColor = Color.White;
                dgvCustomer.DefaultCellStyle.BackColor = Color.White;
                dgvCustomer.DefaultCellStyle.ForeColor = Color.Black;
                dgvCustomer.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
                dgvCustomer.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvCustomer.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // center all cells
                dgvCustomer.EnableHeadersVisualStyles = false;
                dgvCustomer.ColumnHeadersDefaultCellStyle.BackColor = Color.Black; // black header
                dgvCustomer.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; // white text
                dgvCustomer.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                dgvCustomer.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // center header text
                dgvCustomer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                dgvCustomer.ColumnHeadersHeight = 50;
                dgvCustomer.RowHeadersVisible = false;
                dgvCustomer.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
                dgvCustomer.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
                dgvCustomer.RowsDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                dgvCustomer.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvCustomer.GridColor = Color.White;
                dgvCustomer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvCustomer.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvCustomer.MultiSelect = false;
                dgvCustomer.AllowUserToAddRows = false;

                dgvCustomer.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Restail_POS.Forms.AddCustomers addForm = new Restail_POS.Forms.AddCustomers(this); // pass "this" to refresh after adding
            addForm.StartPosition = FormStartPosition.CenterScreen;
            addForm.Show();
        }

        private async void btnActiveDebts_Click(object sender, EventArgs e)
        {
            StatusCustomer suppliers = new StatusCustomer();
            suppliers.StartPosition = FormStartPosition.Manual;
            suppliers.Location = this.Location;
            suppliers.Show();

            await Task.Delay(200);
            this.Hide();
        }
    }
}
