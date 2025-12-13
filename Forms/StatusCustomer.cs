using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restail_POS.Forms
{
    public partial class StatusCustomer : Form
    {
        public StatusCustomer()
        {
            InitializeComponent();
            this.Load += StatusCustomer_Load;
            dgvDebts.CellContentClick += dgvDebts_CellContentClick;
        }

        private void StatusCustomer_Load(object sender, EventArgs e)
        {
            LoadDebts();
        }

        public void LoadDebts()
        {
            try
            {
                // Load data
                AppDb.Instance.Table(
                    @"SELECT d.Debt_ID, c.Customer_Name, d.Amount_Due, d.Due_Date, d.Status
          FROM Debt d
          INNER JOIN Customers c ON d.Customer_ID = c.Customer_ID
          ORDER BY d.Due_Date ASC",
                    dgvDebts
                );

                // Hide primary key
                if (dgvDebts.Columns["Debt_ID"] != null)
                    dgvDebts.Columns["Debt_ID"].Visible = false;

                // Column headers
                dgvDebts.Columns["Customer_Name"].HeaderText = "Customer Name";
                dgvDebts.Columns["Amount_Due"].HeaderText = "Amount Due";
                dgvDebts.Columns["Due_Date"].HeaderText = "Due Date";
                dgvDebts.Columns["Status"].HeaderText = "Status";

                // Add the button once
                if (dgvDebts.Columns["Delete"] == null)
                {
                    DataGridViewButtonColumn deleteBtn = new DataGridViewButtonColumn
                    {
                        Name = "Delete",
                        HeaderText = "Action",
                        Text = "Mark Paid",
                        UseColumnTextForButtonValue = true,
                        FlatStyle = FlatStyle.Flat
                    };

                    dgvDebts.Columns.Add(deleteBtn);
                }

                // General DataGridView style
                dgvDebts.BackgroundColor = Color.White;
                dgvDebts.DefaultCellStyle.BackColor = Color.White;
                dgvDebts.DefaultCellStyle.ForeColor = Color.Black;
                dgvDebts.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
                dgvDebts.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvDebts.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // center cell content

                dgvDebts.RowsDefaultCellStyle.BackColor = Color.White;
                dgvDebts.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
                dgvDebts.RowsDefaultCellStyle.Font = new Font("Segoe UI", 12);

                // Column headers
                dgvDebts.EnableHeadersVisualStyles = false;
                dgvDebts.ColumnHeadersDefaultCellStyle.BackColor = Color.Black; // black headers
                dgvDebts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; // white text
                dgvDebts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                dgvDebts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // center header text
                dgvDebts.ColumnHeadersHeight = 50;

                // Button column style
                var btnCol = dgvDebts.Columns["Delete"];
                btnCol.DefaultCellStyle.BackColor = Color.Black;
                btnCol.DefaultCellStyle.ForeColor = Color.White;
                btnCol.DefaultCellStyle.SelectionBackColor = Color.Black;
                btnCol.DefaultCellStyle.SelectionForeColor = Color.White;
                btnCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // Other properties
                dgvDebts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDebts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDebts.MultiSelect = false;
                dgvDebts.AllowUserToAddRows = false;
                dgvDebts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvDebts.GridColor = Color.LightGray;
                dgvDebts.RowHeadersVisible = false;

                dgvDebts.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading debts: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnActiveDebts_Click(object sender, EventArgs e)
        {

        }

        private async void btnCustomerList_Click(object sender, EventArgs e)
        {
            CustomerForm suppliers = new CustomerForm();
            suppliers.StartPosition = FormStartPosition.Manual;
            suppliers.Location = this.Location;
            suppliers.Show();

            await Task.Delay(200);
            this.Hide();
        }

        private void dgvDebts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Validate row and column indexes
            if (e.RowIndex < 0 || e.RowIndex >= dgvDebts.Rows.Count || e.ColumnIndex < 0 || e.ColumnIndex >= dgvDebts.Columns.Count)
                return;

            if (dgvDebts.Columns[e.ColumnIndex].Name == "Delete")
            {
                if (dgvDebts.Columns.Contains("Debt_ID"))
                {
                    var cell = dgvDebts.Rows[e.RowIndex].Cells["Debt_ID"];

                    if (cell != null && cell.Value != null && int.TryParse(cell.Value.ToString(), out int debtId))
                    {
                        DialogResult result = MessageBox.Show(
                            "Mark this debt as paid?",
                            "Confirm",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question
                        );

                        if (result == DialogResult.Yes)
                        {
                            try
                            {
                                AppDb.Instance.Delete("Debt", new { Debt_ID = debtId }, "Debt_ID");
                                LoadDebts();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Error marking debt as paid: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid Debt ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Debt_ID column not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
        private void dgvDebts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDebts.Columns[e.ColumnIndex].Name == "Delete")
            {
                DataGridViewCell cell = dgvDebts.Rows[e.RowIndex].Cells[e.ColumnIndex];

                cell.Style.BackColor = Color.Black;
                cell.Style.ForeColor = Color.White;
                cell.Style.SelectionBackColor = Color.Black;
                cell.Style.SelectionForeColor = Color.White;
            }
        }

        private void dgvDebts_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
        }
    }
}
