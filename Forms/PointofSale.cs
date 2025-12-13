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
    public partial class PointofSale : Form
    {
        public PointofSale()
        {
            InitializeComponent();
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {

        }

        private void PointofSale_Load(object sender, EventArgs e)
        {
            var db = AppDb.Instance;
            // Load Products
            DataTable dtProduct = db.TableData("SELECT Product_ID, Product_Name FROM Products ORDER BY Product_Name ASC");
            cboProduct.DataSource = dtProduct;
            cboProduct.DisplayMember = "Product_Name";
            cboProduct.ValueMember = "Product_ID";
            cboProduct.SelectedIndex = -1;

            // Load Customers
            DataTable dtCustomer = db.TableData("SELECT Customer_ID, Customer_Name FROM Customers ORDER BY Customer_Name ASC");
            cboCustomer.DataSource = dtCustomer;
            cboCustomer.DisplayMember = "Customer_Name";
            cboCustomer.ValueMember = "Customer_ID";
            cboCustomer.SelectedIndex = -1;

  
            LoadSales();
        }

        private void LoadSales()
        {
            try
            {
                var db = AppDb.Instance;
                DataTable dtSales = db.TableData(@"
        SELECT 
            p.Product_Name, 
            s.Quantity_Sold, 
            s.Total_Amount
        FROM Sales s
        INNER JOIN Products p ON s.Product_ID = p.Product_ID
        ORDER BY s.Sales_ID ASC
    ");

                dgvSales.DataSource = null;
                dgvSales.DataSource = dtSales;

                // Rename headers
                if (dgvSales.Columns.Contains("Product_Name"))
                    dgvSales.Columns["Product_Name"].HeaderText = "Product Name";
                if (dgvSales.Columns.Contains("Quantity_Sold"))
                    dgvSales.Columns["Quantity_Sold"].HeaderText = "Quantity";
                if (dgvSales.Columns.Contains("Total_Amount"))
                    dgvSales.Columns["Total_Amount"].HeaderText = "Total Amount";

                // General style
                dgvSales.BackgroundColor = Color.White;
                dgvSales.DefaultCellStyle.BackColor = Color.White;
                dgvSales.DefaultCellStyle.ForeColor = Color.Black;
                dgvSales.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
                dgvSales.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvSales.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // center all cells

                // Numeric columns right-aligned
                if (dgvSales.Columns.Contains("Quantity_Sold"))
                    dgvSales.Columns["Quantity_Sold"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                if (dgvSales.Columns.Contains("Total_Amount"))
                    dgvSales.Columns["Total_Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                // Column headers
                dgvSales.EnableHeadersVisualStyles = false;
                dgvSales.ColumnHeadersDefaultCellStyle.BackColor = Color.Black; // black header
                dgvSales.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; // white text
                dgvSales.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                dgvSales.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // center header text
                dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                dgvSales.ColumnHeadersHeight = 50;

                dgvSales.RowHeadersVisible = false;
                dgvSales.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
                dgvSales.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
                dgvSales.RowsDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);

                dgvSales.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvSales.GridColor = Color.White;

                dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvSales.MultiSelect = false;
                dgvSales.AllowUserToAddRows = false;
                dgvSales.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales: " + ex.Message,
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

        private async void btnInventory_Click(object sender, EventArgs e)
        {
            InventoryForm inventory = new InventoryForm();
            inventory.StartPosition = FormStartPosition.Manual;
            inventory.Location = this.Location;
            inventory.Show();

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

        private void btnSales_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var db = AppDb.Instance;

            if (cboProduct.SelectedIndex != -1)
            {
                if (numericDown.Value > 0)
                {
                    if (cboCustomer.SelectedIndex != -1)
                    {
                        if (!string.IsNullOrWhiteSpace(cboPaymentType.Text))
                        {
                            try
                            {
                                int productId = (int)cboProduct.SelectedValue;
                                int quantity = (int)numericDown.Value;

                                // GET product price & stock
                                DataTable dtProduct = db.TableData($"SELECT Price, Quantity FROM Products WHERE Product_ID = {productId}");

                                if (dtProduct.Rows.Count > 0)
                                {
                                    decimal price = Convert.ToDecimal(dtProduct.Rows[0]["Price"]);
                                    int currentStock = Convert.ToInt32(dtProduct.Rows[0]["Quantity"]);

                                    // Check stock
                                    if (quantity <= currentStock)
                                    {
                                        // Save sale
                                        var saleData = new
                                        {
                                            Product_ID = productId,
                                            Customer_ID = (int)cboCustomer.SelectedValue,
                                            Quantity_Sold = quantity,
                                            Total_Amount = price * quantity,
                                            Date_Sold = DateTime.Now.Date,
                                            Payment_Status = cboPaymentType.Text
                                        };

                                        bool success = db.Save("Sales", saleData);

                                        if (success)
                                        {
                                            // Deduct stock
                                            db.CUD( "UPDATE Products SET Quantity = Quantity - @qty WHERE Product_ID = @id",
                                            new { qty = quantity, id = productId }
                                             );
                                            // Add to debt table if credit
                                            if (cboPaymentType.Text == "On Credit (Add to Debt)")
                                            {
                                                var debtData = new
                                                {
                                                    Customer_ID = (int)cboCustomer.SelectedValue,
                                                    Amount_Due = price * quantity,
                                                    Due_Date = DateTime.Now.AddDays(30).Date,
                                                    Status = "Unpaid"
                                                };

                                                db.Save("Debt", debtData);
                                            }

                                            LoadSales();

                                            MessageBox.Show("Sale recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                            // Reset fields
                                            cboProduct.SelectedIndex = -1;
                                            cboCustomer.SelectedIndex = -1;
                                            cboPaymentType.SelectedIndex = -1;
                                            numericDown.Value = 1;
                                        }
                                        else
                                        {
                                            MessageBox.Show("Failed to record sale.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    }
                                    else
                                    {
                                        MessageBox.Show($"Only {currentStock} stock available.", "Not Enough Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Product not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Please select a payment type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please select a customer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a product.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
