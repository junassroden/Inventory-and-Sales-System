using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration; 
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restail_POS
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await LoadTotalSalesAmount();
            await LoadStockCount();
            await LoadSalesDashboard();
            await LoadDebtDashboard();
            await LoadLowStockAlert();
            await LoadRecentSales();
            await LoadLowStockProducts();
        }

        private async Task LoadLowStockProducts()
        {
            try
            {
                // SQL query to get only Item Name, Quantity, and Min_Level where stock is low
                string query = @"
            SELECT 
                p.Product_Name AS [Item Name],
                p.Quantity AS [Stock],
                p.Min_Level AS [Minimum Level]
            FROM Products p
            WHERE p.Quantity < p.Min_Level
            ORDER BY p.Quantity ASC
        ";

                // Load data into DataGridView
                DataTable dt = await Task.Run(() => AppDb.Instance.TableData(query));
                dgvLowStock.DataSource = dt;

                // Styling same as dgvProducts
                dgvLowStock.BackgroundColor = Color.White;
                dgvLowStock.DefaultCellStyle.BackColor = Color.White;
                dgvLowStock.DefaultCellStyle.ForeColor = Color.Black;

                dgvLowStock.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
                dgvLowStock.DefaultCellStyle.SelectionForeColor = Color.Black;

                dgvLowStock.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
                dgvLowStock.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvLowStock.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                dgvLowStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                dgvLowStock.ColumnHeadersHeight = 50;

                dgvLowStock.RowsDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);

                dgvLowStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvLowStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvLowStock.MultiSelect = false;
                dgvLowStock.AllowUserToAddRows = false;
                dgvLowStock.ClearSelection();
                dgvLowStock.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvLowStock.GridColor = Color.LightGray;

                // Make the "Minimum Level" column font red
                if (dgvLowStock.Columns["Minimum Level"] != null)
                {
                    dgvLowStock.Columns["Minimum Level"].DefaultCellStyle.ForeColor = Color.Red;
                    dgvLowStock.Columns["Minimum Level"].DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading low stock products: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadSalesDashboard()
        {
            try
            {
                // Get total sales amount
                DataTable dtTotal = AppDb.Instance.TableData(
                    "SELECT SUM(Total_Amount) AS TotalSales FROM Sales"
                );

                decimal totalSales = 0;
                if (dtTotal.Rows.Count > 0 && dtTotal.Rows[0]["TotalSales"] != DBNull.Value)
                {
                    totalSales = Convert.ToDecimal(dtTotal.Rows[0]["TotalSales"]);
                }
                lblTotalSales.Text = totalSales.ToString("C2"); // e.g., ₱1,234.56

                // Get total number of sales rows
                DataTable dtCount = AppDb.Instance.TableData(
                    "SELECT COUNT(*) AS TotalRows FROM Sales"
                );

                int totalRows = 0;
                if (dtCount.Rows.Count > 0 && dtCount.Rows[0]["TotalRows"] != DBNull.Value)
                {
                    totalRows = Convert.ToInt32(dtCount.Rows[0]["TotalRows"]);
                }
                lblSale.Text = $"{totalRows} sale{(totalRows != 1 ? "s" : "")}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadLowStockAlert()
        {
            try
            {
                // Count products where Quantity < Min_Level
                DataTable dtLowStock = await Task.Run(() =>
                    AppDb.Instance.TableData(
                        "SELECT COUNT(*) AS LowStockCount FROM Products WHERE Quantity < Min_Level"
                    )
                );

                int lowStockCount = 0;
                if (dtLowStock.Rows.Count > 0 && dtLowStock.Rows[0]["LowStockCount"] != DBNull.Value)
                {
                    lowStockCount = Convert.ToInt32(dtLowStock.Rows[0]["LowStockCount"]);
                }

                // Display on lblLowStockAlert
                lblLowStockAlert.Text = $"{lowStockCount} product{(lowStockCount != 1 ? "s" : "")}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading low stock alert: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadRecentSales()
        {
            try
            {
                // SQL query to get recent sales: Product Name, Supplier, Date Sold, Total Value
                string query = @"
            SELECT 
                p.Product_Name AS [Item Name],
                s.Supplier_Name AS [Supplier],
                sa.Date_Sold AS [Date],
                sa.Total_Amount AS [Total Value]
            FROM Sales sa
            INNER JOIN Products p ON sa.Product_ID = p.Product_ID
            LEFT JOIN Suppliers s ON p.Supplier_ID = s.Supplier_ID
            ORDER BY sa.Date_Sold DESC
        ";

                // Load data into DataGridView
                DataTable dt = await Task.Run(() => AppDb.Instance.TableData(query));
                dgvRecentSale.DataSource = dt;

                // Styling same as dgvProducts
                dgvRecentSale.BackgroundColor = Color.White;
                dgvRecentSale.DefaultCellStyle.BackColor = Color.White;
                dgvRecentSale.DefaultCellStyle.ForeColor = Color.Black;

                dgvRecentSale.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
                dgvRecentSale.DefaultCellStyle.SelectionForeColor = Color.Black;

                dgvRecentSale.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
                dgvRecentSale.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvRecentSale.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                dgvRecentSale.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                dgvRecentSale.ColumnHeadersHeight = 50;

                dgvRecentSale.RowsDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);

                dgvRecentSale.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvRecentSale.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvRecentSale.MultiSelect = false;
                dgvRecentSale.AllowUserToAddRows = false;
                dgvRecentSale.ClearSelection();
                dgvRecentSale.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvRecentSale.GridColor = Color.LightGray;

                // Optional: format the Total Value as currency
                if (dgvRecentSale.Columns["Total Value"] != null)
                    dgvRecentSale.Columns["Total Value"].DefaultCellStyle.Format = "C2";

                // Optional: format Date column
                if (dgvRecentSale.Columns["Date"] != null)
                    dgvRecentSale.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading recent sales: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadDebtDashboard()
        {
            try
            {
                // Get total debt amount
                DataTable dtTotal = AppDb.Instance.TableData(
                    "SELECT SUM(Amount_Due) AS TotalDebt FROM Debt WHERE Status = 'Unpaid'"
                );

                decimal totalDebt = 0;
                if (dtTotal.Rows.Count > 0 && dtTotal.Rows[0]["TotalDebt"] != DBNull.Value)
                {
                    totalDebt = Convert.ToDecimal(dtTotal.Rows[0]["TotalDebt"]);
                }
                lblDebts.Text = totalDebt.ToString("C2"); // e.g., ₱1,234.56

                // Get total number of unpaid debt rows
                DataTable dtCount = AppDb.Instance.TableData(
                    "SELECT COUNT(*) AS TotalUnpaid FROM Debt WHERE Status = 'Unpaid'"
                );

                int totalUnpaid = 0;
                if (dtCount.Rows.Count > 0 && dtCount.Rows[0]["TotalUnpaid"] != DBNull.Value)
                {
                    totalUnpaid = Convert.ToInt32(dtCount.Rows[0]["TotalUnpaid"]);
                }
                lblDeppt.Text = $"{totalUnpaid} unpaid transaction{(totalUnpaid != 1 ? "s" : "")}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading debt dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async Task LoadStockCount()
        {
            try
            {
                // Get all rows from Products table
                DataTable dt = AppDb.Instance.TableData("SELECT * FROM Products");

                int stockCount = dt.Rows.Count;

                lblStock.Text = $"{stockCount} product{(stockCount != 1 ? "s" : "")} in stock";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading stock count: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task LoadTotalSalesAmount()
        {
            try
            {
                // Calculate total value of all products in stock
                DataTable dt = AppDb.Instance.TableData(
                    "SELECT SUM(Quantity * Price) AS TotalValue FROM Products"
                );

                decimal totalValue = 0;

                if (dt.Rows.Count > 0 && dt.Rows[0]["TotalValue"] != DBNull.Value)
                {
                    totalValue = Convert.ToDecimal(dt.Rows[0]["TotalValue"]);
                }

                // Display in lblTotalValue
                lblTotalValue.Text = totalValue.ToString("C2"); // e.g., ₱40.00
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading total value: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async void btnDashboard_Click(object sender, EventArgs e)
        {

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

        private async void btnSuppliers_Click(object sender, EventArgs e)
        {
            SupplierForm suppliers = new SupplierForm();
            suppliers.StartPosition = FormStartPosition.Manual;
            suppliers.Location = this.Location;
            suppliers.Show();

            await Task.Delay(200);
            this.Hide();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
    "Are you sure you want to exit?",
    "Exit Application",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question
);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
