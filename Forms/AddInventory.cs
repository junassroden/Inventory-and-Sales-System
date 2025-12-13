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
    public partial class AddInventory : Form
    {
        private InventoryForm parentForm;
        public AddInventory(InventoryForm parent)
        {
            InitializeComponent();
            parentForm = parent;
            this.Load += AddInventory_Load;
        }
        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void AddInventory_Load(object sender, EventArgs e)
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

            try
            {
                var db = AppDb.Instance;
                DataTable dtSupplier = db.TableData("SELECT Supplier_ID, Supplier_Name FROM Suppliers ORDER BY Supplier_Name ASC");
                cboSupplier.DataSource = dtSupplier;
                cboSupplier.DisplayMember = "Supplier_Name"; 
                cboSupplier.ValueMember = "Supplier_ID";      
                cboSupplier.SelectedIndex = -1;               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                if (cboCategory.SelectedIndex != -1)
                {
                    if (!string.IsNullOrWhiteSpace(txtPrice.Text) && decimal.TryParse(txtPrice.Text, out decimal price))
                    {
                        if (!string.IsNullOrWhiteSpace(txtQuantity.Text) && int.TryParse(txtQuantity.Text, out int quantity))
                        {
                            if (!string.IsNullOrWhiteSpace(txtMimumlevel.Text) && int.TryParse(txtMimumlevel.Text, out int minLevel))
                            {
                                if (quantity < minLevel)
                                {
                                    MessageBox.Show("Quantity cannot be less than the minimum level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }

                                if (cboSupplier.SelectedIndex != -1)
                                {
                                    var productData = new
                                    {
                                        Product_Name = txtProductName.Text,
                                        Category = cboCategory.Text,
                                        Price = price,
                                        Quantity = quantity,
                                        Min_Level = minLevel,
                                        Supplier_ID = (int)cboSupplier.SelectedValue,
                                        DateAdded = dtpDateAdded.Value.Date
                                    };

                                    try
                                    {
                                        bool success = AppDb.Instance.Save("Products", productData);

                                        if (success)
                                        {
                                            MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            parentForm?.LoadProducts();

                                            this.Close();
                                        }
                                        else
                                        {
                                            MessageBox.Show("Failed to add product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Please select a supplier.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Please enter a valid minimum level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Product name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
