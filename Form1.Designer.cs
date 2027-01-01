namespace TimeVaultInventory
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTotalItems;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.Label lblTotalValue;

        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModelName;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.ComboBox cmbBrand;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblStrap;
        private System.Windows.Forms.ComboBox cmbStrap;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFilterCategory;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.Button btnExportCsv;

        private System.Windows.Forms.DataGridView dgvInventory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTotalItems = new System.Windows.Forms.Label();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();

            this.grpInput = new System.Windows.Forms.GroupBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModelName = new System.Windows.Forms.TextBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.cmbBrand = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblStrap = new System.Windows.Forms.Label();
            this.cmbStrap = new System.Windows.Forms.ComboBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFilterCategory = new System.Windows.Forms.Label();
            this.cmbFilterCategory = new System.Windows.Forms.ComboBox();
            this.btnExportCsv = new System.Windows.Forms.Button();

            this.dgvInventory = new System.Windows.Forms.DataGridView();

            this.pnlHeader.SuspendLayout();
            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblTotalItems);
            this.pnlHeader.Controls.Add(this.lblLowStock);
            this.pnlHeader.Controls.Add(this.lblTotalValue);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 64;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(18, 17);
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Text = "TimeVault — Watches & Wall Clocks Inventory";

            // lblTotalItems
            this.lblTotalItems.AutoSize = true;
            this.lblTotalItems.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalItems.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblTotalItems.Location = new System.Drawing.Point(545, 23);
            this.lblTotalItems.Name = "lblTotalItems";
            this.lblTotalItems.Text = "Total Models: 0";

            // lblLowStock
            this.lblLowStock.AutoSize = true;
            this.lblLowStock.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLowStock.ForeColor = System.Drawing.Color.Salmon;
            this.lblLowStock.Location = new System.Drawing.Point(685, 23);
            this.lblLowStock.Name = "lblLowStock";
            this.lblLowStock.Text = "Low Stock: 0";

            // lblTotalValue
            this.lblTotalValue.AutoSize = true;
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.ForeColor = System.Drawing.Color.LightGreen;
            this.lblTotalValue.Location = new System.Drawing.Point(805, 23);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Text = "Stock Value: Rs. 0";

            // grpInput
            this.grpInput.Controls.Add(this.lblModel);
            this.grpInput.Controls.Add(this.txtModelName);
            this.grpInput.Controls.Add(this.lblBrand);
            this.grpInput.Controls.Add(this.cmbBrand);
            this.grpInput.Controls.Add(this.lblCategory);
            this.grpInput.Controls.Add(this.cmbCategory);
            this.grpInput.Controls.Add(this.lblStrap);
            this.grpInput.Controls.Add(this.cmbStrap);
            this.grpInput.Controls.Add(this.lblQty);
            this.grpInput.Controls.Add(this.numQty);
            this.grpInput.Controls.Add(this.lblPrice);
            this.grpInput.Controls.Add(this.txtPrice);
            this.grpInput.Controls.Add(this.btnAdd);
            this.grpInput.Controls.Add(this.btnUpdate);
            this.grpInput.Controls.Add(this.btnDelete);
            this.grpInput.Controls.Add(this.btnClear);
            this.grpInput.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpInput.Location = new System.Drawing.Point(18, 80);
            this.grpInput.Size = new System.Drawing.Size(320, 520);
            this.grpInput.Text = "Watch / Clock Details";

            // lblModel & txtModelName
            this.lblModel.AutoSize = true;
            this.lblModel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblModel.Location = new System.Drawing.Point(16, 35);
            this.lblModel.Text = "Model Name";

            this.txtModelName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtModelName.Location = new System.Drawing.Point(16, 58);
            this.txtModelName.Size = new System.Drawing.Size(286, 28);
            this.txtModelName.Name = "txtModelName";

            // lblBrand & cmbBrand
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBrand.Location = new System.Drawing.Point(16, 98);
            this.lblBrand.Text = "Brand";

            this.cmbBrand.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbBrand.Location = new System.Drawing.Point(16, 121);
            this.cmbBrand.Size = new System.Drawing.Size(286, 28);
            this.cmbBrand.Name = "cmbBrand";

            // lblCategory & cmbCategory
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCategory.Location = new System.Drawing.Point(16, 161);
            this.lblCategory.Text = "Category";

            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCategory.Location = new System.Drawing.Point(16, 184);
            this.cmbCategory.Size = new System.Drawing.Size(286, 28);
            this.cmbCategory.Name = "cmbCategory";

            // lblStrap & cmbStrap
            this.lblStrap.AutoSize = true;
            this.lblStrap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStrap.Location = new System.Drawing.Point(16, 224);
            this.lblStrap.Text = "Strap / Body Material";

            this.cmbStrap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbStrap.Location = new System.Drawing.Point(16, 247);
            this.cmbStrap.Size = new System.Drawing.Size(286, 28);
            this.cmbStrap.Name = "cmbStrap";

            // lblQty & numQty
            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblQty.Location = new System.Drawing.Point(16, 287);
            this.lblQty.Text = "Stock Quantity";

            this.numQty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numQty.Location = new System.Drawing.Point(16, 310);
            this.numQty.Size = new System.Drawing.Size(130, 28);
            this.numQty.Maximum = 100000;
            this.numQty.Name = "numQty";

            // lblPrice & txtPrice
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPrice.Location = new System.Drawing.Point(162, 287);
            this.lblPrice.Text = "Unit Price";

            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPrice.Location = new System.Drawing.Point(162, 310);
            this.txtPrice.Size = new System.Drawing.Size(140, 28);
            this.txtPrice.Name = "txtPrice";

            // btnAdd
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(16, 365);
            this.btnAdd.Size = new System.Drawing.Size(136, 40);
            this.btnAdd.Text = "Add Item";
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnUpdate
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(166, 365);
            this.btnUpdate.Size = new System.Drawing.Size(136, 40);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            // btnDelete
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(16, 418);
            this.btnDelete.Size = new System.Drawing.Size(136, 40);
            this.btnDelete.Text = "Delete";
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnClear
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(166, 418);
            this.btnClear.Size = new System.Drawing.Size(136, 40);
            this.btnClear.Text = "Clear";
            this.btnClear.Name = "btnClear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // lblSearch & txtSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(356, 84);
            this.lblSearch.Text = "Search (Model / Brand):";

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(356, 108);
            this.txtSearch.Size = new System.Drawing.Size(270, 28);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            // lblFilterCategory & cmbFilterCategory
            this.lblFilterCategory.AutoSize = true;
            this.lblFilterCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFilterCategory.Location = new System.Drawing.Point(642, 84);
            this.lblFilterCategory.Text = "Filter Category:";

            this.cmbFilterCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbFilterCategory.Location = new System.Drawing.Point(642, 108);
            this.cmbFilterCategory.Size = new System.Drawing.Size(200, 28);
            this.cmbFilterCategory.Name = "cmbFilterCategory";
            this.cmbFilterCategory.SelectedIndexChanged += new System.EventHandler(this.cmbFilterCategory_SelectedIndexChanged);

            // btnExportCsv
            this.btnExportCsv.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnExportCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCsv.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExportCsv.ForeColor = System.Drawing.Color.White;
            this.btnExportCsv.Location = new System.Drawing.Point(856, 105);
            this.btnExportCsv.Size = new System.Drawing.Size(144, 34);
            this.btnExportCsv.Text = "Export CSV";
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);

            // dgvInventory
            this.dgvInventory.BackgroundColor = System.Drawing.Color.White;
            this.dgvInventory.Location = new System.Drawing.Point(356, 148);
            this.dgvInventory.Size = new System.Drawing.Size(644, 452);
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInventory_CellClick);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1020, 620);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.dgvInventory);
            this.Controls.Add(this.cmbFilterCategory);
            this.Controls.Add(this.lblFilterCategory);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.grpInput);
            this.Controls.Add(this.pnlHeader);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TimeVault — Watches & Wall Clocks Store Inventory";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}