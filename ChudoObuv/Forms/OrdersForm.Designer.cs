namespace ChudoObuv.Forms
{
    partial class OrdersForm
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
            this.ordersGrid = new System.Windows.Forms.DataGridView();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.backButton = new ChudoObuv.Controls.SecondaryButton();
            this.countLabel = new System.Windows.Forms.Label();
            this.deleteButton = new ChudoObuv.Controls.SecondaryButton();
            this.detailsButton = new ChudoObuv.Controls.SecondaryButton();
            this.addButton = new ChudoObuv.Controls.AccentButton();
            this.orderIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pairCountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalAmountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.ordersGrid)).BeginInit();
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
            this.headerControl.Title = "Список заказов";
            //
            // ordersGrid
            //
            this.ordersGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.orderIdColumn,
                this.orderDateColumn,
                this.customerColumn,
                this.pairCountColumn,
                this.totalAmountColumn});
            this.ordersGrid.AllowUserToAddRows = false;
            this.ordersGrid.AllowUserToDeleteRows = false;
            this.ordersGrid.AllowUserToResizeRows = false;
            this.ordersGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.ordersGrid.Location = new System.Drawing.Point(12, 96);
            this.ordersGrid.MultiSelect = false;
            this.ordersGrid.Name = "ordersGrid";
            this.ordersGrid.ReadOnly = true;
            this.ordersGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ordersGrid.Size = new System.Drawing.Size(1016, 510);
            this.ordersGrid.TabIndex = 1;
            this.ordersGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.OnOrdersGridCellDoubleClick);
            //
            // footerPanel
            //
            this.footerPanel.Controls.Add(this.backButton);
            this.footerPanel.Controls.Add(this.countLabel);
            this.footerPanel.Controls.Add(this.deleteButton);
            this.footerPanel.Controls.Add(this.detailsButton);
            this.footerPanel.Controls.Add(this.addButton);
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(246)))), ((int)(((byte)(231)))));
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 620);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(1040, 60);
            this.footerPanel.TabIndex = 2;
            //
            // backButton
            //
            this.backButton.Location = new System.Drawing.Point(12, 10);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 3;
            this.backButton.Text = "Назад";
            this.backButton.Click += new System.EventHandler(this.OnBackButtonClick);
            //
            // countLabel
            //
            this.countLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.countLabel.Location = new System.Drawing.Point(148, 18);
            this.countLabel.Name = "countLabel";
            this.countLabel.Size = new System.Drawing.Size(220, 24);
            this.countLabel.TabIndex = 4;
            this.countLabel.Text = "";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // deleteButton
            //
            this.deleteButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.deleteButton.Location = new System.Drawing.Point(442, 10);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(170, 40);
            this.deleteButton.TabIndex = 5;
            this.deleteButton.Text = "Удалить заказ";
            this.deleteButton.Click += new System.EventHandler(this.OnDeleteButtonClick);
            //
            // detailsButton
            //
            this.detailsButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.detailsButton.Location = new System.Drawing.Point(624, 10);
            this.detailsButton.Name = "detailsButton";
            this.detailsButton.Size = new System.Drawing.Size(200, 40);
            this.detailsButton.TabIndex = 6;
            this.detailsButton.Text = "Состав заказа";
            this.detailsButton.Click += new System.EventHandler(this.OnDetailsButtonClick);
            //
            // addButton
            //
            this.addButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.addButton.Location = new System.Drawing.Point(836, 10);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(192, 40);
            this.addButton.TabIndex = 7;
            this.addButton.Text = "Добавить заказ";
            this.addButton.Click += new System.EventHandler(this.OnAddButtonClick);
            //
            // orderIdColumn
            //
            this.orderIdColumn.DataPropertyName = "Id";
            this.orderIdColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.orderIdColumn.HeaderText = "№ заказа";
            this.orderIdColumn.Name = "orderIdColumn";
            this.orderIdColumn.ReadOnly = true;
            this.orderIdColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.orderIdColumn.Width = 110;
            //
            // orderDateColumn
            //
            this.orderDateColumn.DataPropertyName = "OrderDate";
            this.orderDateColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.orderDateColumn.DefaultCellStyle.Format = "dd.MM.yyyy";
            this.orderDateColumn.HeaderText = "Дата заказа";
            this.orderDateColumn.Name = "orderDateColumn";
            this.orderDateColumn.ReadOnly = true;
            this.orderDateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.orderDateColumn.Width = 150;
            //
            // customerColumn
            //
            this.customerColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.customerColumn.DataPropertyName = "CustomerFullName";
            this.customerColumn.HeaderText = "ФИО клиента";
            this.customerColumn.Name = "customerColumn";
            this.customerColumn.ReadOnly = true;
            this.customerColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // pairCountColumn
            //
            this.pairCountColumn.DataPropertyName = "PairCount";
            this.pairCountColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.pairCountColumn.HeaderText = "Пар";
            this.pairCountColumn.Name = "pairCountColumn";
            this.pairCountColumn.ReadOnly = true;
            this.pairCountColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.pairCountColumn.Width = 80;
            //
            // totalAmountColumn
            //
            this.totalAmountColumn.DataPropertyName = "TotalAmount";
            this.totalAmountColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.totalAmountColumn.DefaultCellStyle.Format = "N2";
            this.totalAmountColumn.HeaderText = "Сумма, ₽";
            this.totalAmountColumn.Name = "totalAmountColumn";
            this.totalAmountColumn.ReadOnly = true;
            this.totalAmountColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.totalAmountColumn.Width = 160;
            //
            // OrdersForm
            //
            this.ClientSize = new System.Drawing.Size(1040, 680);
            this.MinimumSize = new System.Drawing.Size(960, 640);
            this.Controls.Add(this.headerControl);
            this.Controls.Add(this.ordersGrid);
            this.Controls.Add(this.footerPanel);
            this.Name = "OrdersForm";
            this.Text = "Чудо Обувь — Список заказов";
            this.Load += new System.EventHandler(this.OnFormLoad);
            ((System.ComponentModel.ISupportInitialize)(this.ordersGrid)).EndInit();
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private ChudoObuv.Controls.HeaderControl headerControl;
        private System.Windows.Forms.DataGridView ordersGrid;
        private System.Windows.Forms.Panel footerPanel;
        private ChudoObuv.Controls.SecondaryButton backButton;
        private System.Windows.Forms.Label countLabel;
        private ChudoObuv.Controls.SecondaryButton deleteButton;
        private ChudoObuv.Controls.SecondaryButton detailsButton;
        private ChudoObuv.Controls.AccentButton addButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderIdColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pairCountColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalAmountColumn;
    }
}
