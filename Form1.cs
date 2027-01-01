using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TimeVaultInventory
{
    public partial class Form1 : Form
    {
        private int selectedItemId = -1;

        public Form1()
        {
            InitializeComponent();
            InitializeComboBoxes();
            ConfigureGrid();
            LoadInventory();
        }

        private void InitializeComboBoxes()
        {
            string[] brands = { "Casio", "Citizen", "Seiko", "Rado", "Quartz", "Other" };
            string[] categories = { "Men's Watch", "Women's Watch", "Smart Watch", "Wall Clock", "Straps & Batteries" };
            string[] straps = { "Leather", "Stainless Steel", "Silicone", "Wood/Plastic", "N/A" };

            if (cmbBrand.Items.Count == 0)
                cmbBrand.Items.AddRange(brands);

            if (cmbCategory.Items.Count == 0)
                cmbCategory.Items.AddRange(categories);

            if (cmbStrap.Items.Count == 0)
                cmbStrap.Items.AddRange(straps);

            if (cmbFilterCategory.Items.Count == 0)
            {
                cmbFilterCategory.Items.Add("All");
                cmbFilterCategory.Items.AddRange(categories);
            }

            cmbFilterCategory.SelectedIndex = 0;
        }

        private void ConfigureGrid()
        {
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.MultiSelect = false;
            dgvInventory.ReadOnly = true;
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.RowHeadersVisible = false;
        }

        private DataTable CreateInventoryTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ItemID", typeof(int));
            dt.Columns.Add("ModelName", typeof(string));
            dt.Columns.Add("Brand", typeof(string));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("StrapMaterial", typeof(string));
            dt.Columns.Add("StockQuantity", typeof(int));
            dt.Columns.Add("UnitPrice", typeof(double));
            return dt;
        }

        private void LoadInventory(string search = "", string category = "All")
        {
            DataTable dt = CreateInventoryTable();

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string query = @"SELECT ItemID, ModelName, Brand, Category, StrapMaterial, StockQuantity, UnitPrice
                             FROM Watches
                             WHERE (ModelName LIKE @search OR Brand LIKE @search)";

            bool filterByCategory = !string.IsNullOrWhiteSpace(category) && category != "All";
            if (filterByCategory)
                query += " AND Category = @category";

            query += " ORDER BY ItemID DESC";

            using var cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@search", $"%{search.Trim()}%");
            if (filterByCategory)
                cmd.Parameters.AddWithValue("@category", category);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dt.Rows.Add(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.IsDBNull(4) ? "" : reader.GetString(4),
                    reader.GetInt32(5),
                    reader.GetDouble(6)
                );
            }

            dgvInventory.DataSource = dt;
            HighlightLowStockAndUpdateSummary(dt);
        }

        private void HighlightLowStockAndUpdateSummary(DataTable dt)
        {
            int lowStockCount = 0;
            double totalInventoryValue = 0;

            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (row.Cells["StockQuantity"].Value != null &&
                    int.TryParse(row.Cells["StockQuantity"].Value.ToString(), out int qty))
                {
                    if (qty <= 3)
                    {
                        row.DefaultCellStyle.BackColor = Color.MistyRose;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                        lowStockCount++;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }

                    if (row.Cells["UnitPrice"].Value != null &&
                        double.TryParse(row.Cells["UnitPrice"].Value.ToString(), out double price))
                    {
                        totalInventoryValue += qty * price;
                    }
                }
            }

            lblTotalItems.Text = $"Total Models: {dt.Rows.Count}";
            lblLowStock.Text = $"Low Stock: {lowStockCount}";
            lblTotalValue.Text = $"Stock Value: Rs. {totalInventoryValue:N0}";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out double price))
                return;

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string query = @"INSERT INTO Watches (ModelName, Brand, Category, StrapMaterial, StockQuantity, UnitPrice)
                             VALUES (@model, @brand, @cat, @strap, @qty, @price)";

            using var cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@model", txtModelName.Text.Trim());
            cmd.Parameters.AddWithValue("@brand", cmbBrand.Text.Trim());
            cmd.Parameters.AddWithValue("@cat", cmbCategory.Text.Trim());
            cmd.Parameters.AddWithValue("@strap", cmbStrap.Text.Trim());
            cmd.Parameters.AddWithValue("@qty", (int)numQty.Value);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Item added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
            LoadInventory(txtSearch.Text, cmbFilterCategory.Text);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedItemId == -1)
            {
                MessageBox.Show("Please select an item from the table first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out double price))
                return;

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string query = @"UPDATE Watches
                             SET ModelName = @model,
                                 Brand = @brand,
                                 Category = @cat,
                                 StrapMaterial = @strap,
                                 StockQuantity = @qty,
                                 UnitPrice = @price
                             WHERE ItemID = @id";

            using var cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", selectedItemId);
            cmd.Parameters.AddWithValue("@model", txtModelName.Text.Trim());
            cmd.Parameters.AddWithValue("@brand", cmbBrand.Text.Trim());
            cmd.Parameters.AddWithValue("@cat", cmbCategory.Text.Trim());
            cmd.Parameters.AddWithValue("@strap", cmbStrap.Text.Trim());
            cmd.Parameters.AddWithValue("@qty", (int)numQty.Value);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Item updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
            LoadInventory(txtSearch.Text, cmbFilterCategory.Text);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedItemId == -1)
            {
                MessageBox.Show("Please select an item to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                string query = "DELETE FROM Watches WHERE ItemID = @id";
                using var cmd = new SqliteCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", selectedItemId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Item deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadInventory(txtSearch.Text, cmbFilterCategory.Text);
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (dgvInventory.Rows.Count == 0)
            {
                MessageBox.Show("No inventory data to export.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"TimeVault_Inventory_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                Title = "Export Inventory to CSV"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var sb = new StringBuilder();

                    string[] headers = new string[dgvInventory.Columns.Count];
                    for (int i = 0; i < dgvInventory.Columns.Count; i++)
                        headers[i] = EscapeCsv(dgvInventory.Columns[i].HeaderText);
                    sb.AppendLine(string.Join(",", headers));

                    foreach (DataGridViewRow row in dgvInventory.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string[] cells = new string[dgvInventory.Columns.Count];
                        for (int i = 0; i < dgvInventory.Columns.Count; i++)
                            cells[i] = EscapeCsv(row.Cells[i].Value?.ToString() ?? "");
                        sb.AppendLine(string.Join(",", cells));
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Inventory exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInventory.Rows[e.RowIndex];
                selectedItemId = Convert.ToInt32(row.Cells["ItemID"].Value);
                txtModelName.Text = row.Cells["ModelName"].Value?.ToString() ?? "";
                cmbBrand.Text = row.Cells["Brand"].Value?.ToString() ?? "";
                cmbCategory.Text = row.Cells["Category"].Value?.ToString() ?? "";
                cmbStrap.Text = row.Cells["StrapMaterial"].Value?.ToString() ?? "";

                if (decimal.TryParse(row.Cells["StockQuantity"].Value?.ToString(), out decimal qty))
                    numQty.Value = Math.Clamp(qty, numQty.Minimum, numQty.Maximum);

                txtPrice.Text = row.Cells["UnitPrice"].Value?.ToString() ?? "";
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadInventory(txtSearch.Text, cmbFilterCategory.Text);
        }

        private void cmbFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadInventory(txtSearch.Text, cmbFilterCategory.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private bool ValidateInputs(out double price)
        {
            price = 0;

            if (string.IsNullOrWhiteSpace(txtModelName.Text))
            {
                MessageBox.Show("Please enter a Model Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtModelName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbBrand.Text))
            {
                MessageBox.Show("Please select or enter a Brand.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbBrand.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbCategory.Text))
            {
                MessageBox.Show("Please select or enter a Category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return false;
            }

            if (!double.TryParse(txtPrice.Text.Trim(), out price) || price < 0)
            {
                MessageBox.Show("Please enter a valid non-negative Unit Price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            selectedItemId = -1;
            txtModelName.Clear();
            txtPrice.Clear();
            numQty.Value = 0;
            cmbBrand.SelectedIndex = -1;
            cmbCategory.SelectedIndex = -1;
            cmbStrap.SelectedIndex = -1;
            txtModelName.Focus();
        }
    }
}