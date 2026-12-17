namespace ChudoObuv.Forms
{
    partial class OrderForm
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
            this.components = new System.ComponentModel.Container();
            this.headerControl = new ChudoObuv.Controls.HeaderControl();
            this.orderDateLabel = new System.Windows.Forms.Label();
            this.orderDateValueLabel = new System.Windows.Forms.Label();
            this.customerLabel = new System.Windows.Forms.Label();
            this.customerComboBox = new System.Windows.Forms.ComboBox();
            this.itemsGrid = new System.Windows.Forms.DataGridView();
            this.quantityLabel = new System.Windows.Forms.Label();
            this.quantityNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.availabilityLabel = new System.Windows.Forms.Label();
            this.removeButton = new ChudoObuv.Controls.SecondaryButton();
            this.totalLabel = new System.Windows.Forms.Label();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.backButton = new ChudoObuv.Controls.SecondaryButton();
            this.rejectButton = new ChudoObuv.Controls.SecondaryButton();
            this.confirmButton = new ChudoObuv.Controls.AccentButton();
            this.productNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.manufacturerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sizeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unitPriceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.amountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.itemsGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quantityNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.customerErrorProvider)).BeginInit();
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
            this.headerControl.Title = "Оформление заказа";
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
            // orderDateValueLabel
            //
            this.orderDateValueLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.orderDateValueLabel.Location = new System.Drawing.Point(126, 98);
            this.orderDateValueLabel.Name = "orderDateValueLabel";
            this.orderDateValueLabel.Size = new System.Drawing.Size(120, 24);
            this.orderDateValueLabel.TabIndex = 2;
            this.orderDateValueLabel.Text = "";
            this.orderDateValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // customerLabel
            //
            this.customerLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.customerLabel.Location = new System.Drawing.Point(270, 98);
            this.customerLabel.Name = "customerLabel";
            this.customerLabel.Size = new System.Drawing.Size(76, 24);
            this.customerLabel.TabIndex = 3;
            this.customerLabel.Text = "Клиент:";
            this.customerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // customerComboBox
            //
            this.customerComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.customerComboBox.Location = new System.Drawing.Point(350, 96);
            this.customerComboBox.Name = "customerComboBox";
            this.customerComboBox.Size = new System.Drawing.Size(380, 27);
            this.customerComboBox.TabIndex = 4;
            this.customerComboBox.SelectedIndexChanged += new System.EventHandler(this.OnCustomerSelectedIndexChanged);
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
            this.itemsGrid.SelectionChanged += new System.EventHandler(this.OnItemsGridSelectionChanged);
            //
            // quantityLabel
            //
            this.quantityLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.quantityLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.quantityLabel.Location = new System.Drawing.Point(12, 568);
            this.quantityLabel.Name = "quantityLabel";
            this.quantityLabel.Size = new System.Drawing.Size(210, 26);
            this.quantityLabel.TabIndex = 6;
            this.quantityLabel.Text = "Количество пар в позиции:";
            this.quantityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // quantityNumericUpDown
            //
            this.quantityNumericUpDown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.quantityNumericUpDown.Location = new System.Drawing.Point(226, 567);
            this.quantityNumericUpDown.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.quantityNumericUpDown.Name = "quantityNumericUpDown";
            this.quantityNumericUpDown.Size = new System.Drawing.Size(80, 27);
            this.quantityNumericUpDown.TabIndex = 7;
            this.quantityNumericUpDown.Value = new decimal(new int[] {1, 0, 0, 0});
            this.quantityNumericUpDown.ValueChanged += new System.EventHandler(this.OnQuantityValueChanged);
            //
            // availabilityLabel
            //
            this.availabilityLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.availabilityLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.availabilityLabel.Location = new System.Drawing.Point(314, 568);
            this.availabilityLabel.Name = "availabilityLabel";
            this.availabilityLabel.Size = new System.Drawing.Size(170, 26);
            this.availabilityLabel.TabIndex = 8;
            this.availabilityLabel.Text = "";
            this.availabilityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // removeButton
            //
            this.removeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.removeButton.Location = new System.Drawing.Point(490, 561);
            this.removeButton.Name = "removeButton";
            this.removeButton.Size = new System.Drawing.Size(170, 40);
            this.removeButton.TabIndex = 9;
            this.removeButton.Text = "Удалить позицию";
            this.removeButton.Click += new System.EventHandler(this.OnRemoveButtonClick);
            //
            // totalLabel
            //
            this.totalLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.totalLabel.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold);
            this.totalLabel.Location = new System.Drawing.Point(680, 562);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(348, 38);
            this.totalLabel.TabIndex = 10;
            this.totalLabel.Text = "Итого:";
            this.totalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // footerPanel
            //
            this.footerPanel.Controls.Add(this.backButton);
            this.footerPanel.Controls.Add(this.rejectButton);
            this.footerPanel.Controls.Add(this.confirmButton);
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(246)))), ((int)(((byte)(231)))));
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 620);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(1040, 60);
            this.footerPanel.TabIndex = 11;
            //
            // backButton
            //
            this.backButton.Location = new System.Drawing.Point(12, 10);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 12;
            this.backButton.Text = "Назад";
            this.backButton.Click += new System.EventHandler(this.OnBackButtonClick);
            //
            // rejectButton
            //
            this.rejectButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.rejectButton.Location = new System.Drawing.Point(584, 10);
            this.rejectButton.Name = "rejectButton";
            this.rejectButton.Size = new System.Drawing.Size(214, 40);
            this.rejectButton.TabIndex = 13;
            this.rejectButton.Text = "Отказаться от заказа";
            this.rejectButton.Click += new System.EventHandler(this.OnRejectButtonClick);
            //
            // confirmButton
            //
            this.confirmButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.confirmButton.Location = new System.Drawing.Point(810, 10);
            this.confirmButton.Name = "confirmButton";
            this.confirmButton.Size = new System.Drawing.Size(218, 40);
            this.confirmButton.TabIndex = 14;
            this.confirmButton.Text = "Подтвердить заказ";
            this.confirmButton.Click += new System.EventHandler(this.OnConfirmButtonClick);
            //
            // customerErrorProvider
            //
            this.customerErrorProvider.ContainerControl = this;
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
            // OrderForm
            //
            this.ClientSize = new System.Drawing.Size(1040, 680);
            this.MinimumSize = new System.Drawing.Size(960, 640);
            this.Controls.Add(this.headerControl);
            this.Controls.Add(this.orderDateLabel);
            this.Controls.Add(this.orderDateValueLabel);
            this.Controls.Add(this.customerLabel);
            this.Controls.Add(this.customerComboBox);
            this.Controls.Add(this.itemsGrid);
            this.Controls.Add(this.quantityLabel);
            this.Controls.Add(this.quantityNumericUpDown);
            this.Controls.Add(this.availabilityLabel);
            this.Controls.Add(this.removeButton);
            this.Controls.Add(this.totalLabel);
            this.Controls.Add(this.footerPanel);
            this.Name = "OrderForm";
            this.Text = "Чудо Обувь — Оформление заказа";
            this.Load += new System.EventHandler(this.OnFormLoad);
            ((System.ComponentModel.ISupportInitialize)(this.itemsGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quantityNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.customerErrorProvider)).EndInit();
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private ChudoObuv.Controls.HeaderControl headerControl;
        private System.Windows.Forms.Label orderDateLabel;
        private System.Windows.Forms.Label orderDateValueLabel;
        private System.Windows.Forms.Label customerLabel;
        private System.Windows.Forms.ComboBox customerComboBox;
        private System.Windows.Forms.DataGridView itemsGrid;
        private System.Windows.Forms.Label quantityLabel;
        private System.Windows.Forms.NumericUpDown quantityNumericUpDown;
        private System.Windows.Forms.Label availabilityLabel;
        private ChudoObuv.Controls.SecondaryButton removeButton;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.Panel footerPanel;
        private ChudoObuv.Controls.SecondaryButton backButton;
        private ChudoObuv.Controls.SecondaryButton rejectButton;
        private ChudoObuv.Controls.AccentButton confirmButton;
        private System.Windows.Forms.ErrorProvider customerErrorProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn productNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn manufacturerColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sizeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn unitPriceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn amountColumn;
    }
}
