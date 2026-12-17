namespace ChudoObuv.Forms
{
    partial class OrderDetailsForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм

        /// <summary>
        /// Требуемый метод для поддержки конструктора.
        /// </summary>
        private void InitializeComponent()
        {
            this.headerControl = new ChudoObuv.Controls.HeaderControl();
            this.orderDateLabel = new System.Windows.Forms.Label();
            this.orderDatePicker = new System.Windows.Forms.DateTimePicker();
            this.customerLabel = new System.Windows.Forms.Label();
            this.customerValueLabel = new System.Windows.Forms.Label();
            this.itemsGrid = new System.Windows.Forms.DataGridView();
            this.removeButton = new ChudoObuv.Controls.SecondaryButton();
            this.totalLabel = new System.Windows.Forms.Label();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.backButton = new ChudoObuv.Controls.SecondaryButton();
            this.saveButton = new ChudoObuv.Controls.AccentButton();
            this.productNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.manufacturerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sizeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unitPriceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.amountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.itemsGrid)).BeginInit();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // headerControl
            //
            this.headerControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerControl.Location = new System.Drawing.Point(0, 0);
            this.headerControl.Name = "headerControl";
            this.headerControl.Size = new System.Drawing.Size(1040, 80);
            this.headerControl.TabIndex = 0;
            this.headerControl.Title = "Состав заказа";
            //
            // orderDateLabel
            //
            this.orderDateLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.orderDateLabel.Location = new System.Drawing.Point(12, 98);
            this.orderDateLabel.Name = "orderDateLabel";
            this.orderDateLabel.Size = new System.Drawing.Size(110, 24);
            this.orderDateLabel.TabIndex = 1;
            this.orderDateLabel.Text = "Дата заказа:";
            this.orderDateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // orderDatePicker
            //
            this.orderDatePicker.CustomFormat = "dd.MM.yyyy";
            this.orderDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.orderDatePicker.Location = new System.Drawing.Point(126, 96);
            this.orderDatePicker.Name = "orderDatePicker";
            this.orderDatePicker.Size = new System.Drawing.Size(150, 27);
            this.orderDatePicker.TabIndex = 2;
            //
            // customerLabel
            //
            this.customerLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.customerLabel.Location = new System.Drawing.Point(300, 98);
            this.customerLabel.Name = "customerLabel";
            this.customerLabel.Size = new System.Drawing.Size(76, 24);
            this.customerLabel.TabIndex = 3;
            this.customerLabel.Text = "Клиент:";
            this.customerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // customerValueLabel
            //
            this.customerValueLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.customerValueLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.customerValueLabel.Location = new System.Drawing.Point(380, 98);
            this.customerValueLabel.Name = "customerValueLabel";
            this.customerValueLabel.Size = new System.Drawing.Size(640, 24);
            this.customerValueLabel.TabIndex = 4;
            this.customerValueLabel.Text = "";
            this.customerValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // itemsGrid
            //
            this.itemsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.productNameColumn,
                this.manufacturerColumn,
                this.sizeColumn,
                this.quantityColumn,
                this.unitPriceColumn,
                this.amountColumn});
            this.itemsGrid.AllowUserToAddRows = false;
            this.itemsGrid.AllowUserToDeleteRows = false;
            this.itemsGrid.AllowUserToResizeRows = false;
            this.itemsGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.itemsGrid.Location = new System.Drawing.Point(12, 136);
            this.itemsGrid.MultiSelect = false;
            this.itemsGrid.Name = "itemsGrid";
            this.itemsGrid.ReadOnly = true;
            this.itemsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.itemsGrid.Size = new System.Drawing.Size(1016, 410);
            this.itemsGrid.TabIndex = 5;
            //
            // removeButton
            //
            this.removeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.removeButton.Location = new System.Drawing.Point(12, 561);
            this.removeButton.Name = "removeButton";
            this.removeButton.Size = new System.Drawing.Size(180, 40);
            this.removeButton.TabIndex = 6;
            this.removeButton.Text = "Удалить позицию";
            this.removeButton.Click += new System.EventHandler(this.OnRemoveButtonClick);
            //
            // totalLabel
            //
            this.totalLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.totalLabel.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold);
            this.totalLabel.Location = new System.Drawing.Point(560, 562);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(468, 38);
            this.totalLabel.TabIndex = 7;
            this.totalLabel.Text = "Итого:";
            this.totalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // footerPanel
            //
            this.footerPanel.Controls.Add(this.backButton);
            this.footerPanel.Controls.Add(this.saveButton);
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(246)))), ((int)(((byte)(231)))));
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 620);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(1040, 60);
            this.footerPanel.TabIndex = 8;
            //
            // backButton
            //
            this.backButton.Location = new System.Drawing.Point(12, 10);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 9;
            this.backButton.Text = "Назад";
            this.backButton.Click += new System.EventHandler(this.OnBackButtonClick);
            //
            // saveButton
            //
            this.saveButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.saveButton.Location = new System.Drawing.Point(820, 10);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(208, 40);
            this.saveButton.TabIndex = 10;
            this.saveButton.Text = "Сохранить";
            this.saveButton.Click += new System.EventHandler(this.OnSaveButtonClick);
            //
            // productNameColumn
            //
            this.productNameColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.productNameColumn.DataPropertyName = "ProductName";
            this.productNameColumn.HeaderText = "Наименование товара";
            this.productNameColumn.Name = "productNameColumn";
            this.productNameColumn.ReadOnly = true;
            this.productNameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // manufacturerColumn
            //
            this.manufacturerColumn.DataPropertyName = "ManufacturerName";
            this.manufacturerColumn.HeaderText = "Производство";
            this.manufacturerColumn.Name = "manufacturerColumn";
            this.manufacturerColumn.ReadOnly = true;
            this.manufacturerColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.manufacturerColumn.Width = 180;
            //
            // sizeColumn
            //
            this.sizeColumn.DataPropertyName = "SizeText";
            this.sizeColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.sizeColumn.HeaderText = "Размер";
            this.sizeColumn.Name = "sizeColumn";
            this.sizeColumn.ReadOnly = true;
            this.sizeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sizeColumn.Width = 80;
            //
            // quantityColumn
            //
            this.quantityColumn.DataPropertyName = "Quantity";
            this.quantityColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.quantityColumn.HeaderText = "Кол-во";
            this.quantityColumn.Name = "quantityColumn";
            this.quantityColumn.ReadOnly = true;
            this.quantityColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.quantityColumn.Width = 80;
            //
            // unitPriceColumn
            //
            this.unitPriceColumn.DataPropertyName = "UnitPrice";
            this.unitPriceColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.unitPriceColumn.DefaultCellStyle.Format = "N2";
            this.unitPriceColumn.HeaderText = "Цена за пару, ₽";
            this.unitPriceColumn.Name = "unitPriceColumn";
            this.unitPriceColumn.ReadOnly = true;
            this.unitPriceColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.unitPriceColumn.Width = 130;
            //
            // amountColumn
            //
            this.amountColumn.DataPropertyName = "Amount";
            this.amountColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.amountColumn.DefaultCellStyle.Format = "N2";
            this.amountColumn.HeaderText = "Сумма, ₽";
            this.amountColumn.Name = "amountColumn";
            this.amountColumn.ReadOnly = true;
            this.amountColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.amountColumn.Width = 130;
            //
            // OrderDetailsForm
            //
            this.ClientSize = new System.Drawing.Size(1040, 680);
            this.MinimumSize = new System.Drawing.Size(960, 640);
            this.Controls.Add(this.headerControl);
            this.Controls.Add(this.orderDateLabel);
            this.Controls.Add(this.orderDatePicker);
            this.Controls.Add(this.customerLabel);
            this.Controls.Add(this.customerValueLabel);
            this.Controls.Add(this.itemsGrid);
            this.Controls.Add(this.removeButton);
            this.Controls.Add(this.totalLabel);
            this.Controls.Add(this.footerPanel);
            this.Name = "OrderDetailsForm";
            this.Text = "Чудо Обувь — Состав заказа";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OnOrderDetailsFormClosing);
            this.Load += new System.EventHandler(this.OnFormLoad);
            ((System.ComponentModel.ISupportInitialize)(this.itemsGrid)).EndInit();
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private ChudoObuv.Controls.HeaderControl headerControl;
        private System.Windows.Forms.Label orderDateLabel;
        private System.Windows.Forms.DateTimePicker orderDatePicker;
        private System.Windows.Forms.Label customerLabel;
        private System.Windows.Forms.Label customerValueLabel;
        private System.Windows.Forms.DataGridView itemsGrid;
        private ChudoObuv.Controls.SecondaryButton removeButton;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.Panel footerPanel;
        private ChudoObuv.Controls.SecondaryButton backButton;
        private ChudoObuv.Controls.AccentButton saveButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn productNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn manufacturerColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sizeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn unitPriceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn amountColumn;
    }
}
