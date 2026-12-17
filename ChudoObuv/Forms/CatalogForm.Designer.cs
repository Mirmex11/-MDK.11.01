namespace ChudoObuv.Forms
{
    partial class CatalogForm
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
            this.emptyLabel = new System.Windows.Forms.Label();
            this.productsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.filterPanel = new System.Windows.Forms.Panel();
            this.searchLabel = new System.Windows.Forms.Label();
            this.searchTextBox = new System.Windows.Forms.TextBox();
            this.categoryLabel = new System.Windows.Forms.Label();
            this.categoryComboBox = new System.Windows.Forms.ComboBox();
            this.sortLabel = new System.Windows.Forms.Label();
            this.sortComboBox = new System.Windows.Forms.ComboBox();
            this.headerControl = new ChudoObuv.Controls.HeaderControl();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.backButton = new ChudoObuv.Controls.SecondaryButton();
            this.countLabel = new System.Windows.Forms.Label();
            this.ordersButton = new ChudoObuv.Controls.SecondaryButton();
            this.cartButton = new ChudoObuv.Controls.AccentButton();
            this.filterPanel.SuspendLayout();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // emptyLabel
            //
            this.emptyLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.emptyLabel.Font = new System.Drawing.Font("Calibri", 14F);
            this.emptyLabel.Location = new System.Drawing.Point(60, 320);
            this.emptyLabel.Name = "emptyLabel";
            this.emptyLabel.Size = new System.Drawing.Size(920, 60);
            this.emptyLabel.TabIndex = 0;
            this.emptyLabel.Text = "";
            this.emptyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.emptyLabel.Visible = false;
            //
            // productsPanel
            //
            this.productsPanel.AutoScroll = true;
            this.productsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.productsPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.productsPanel.Location = new System.Drawing.Point(0, 140);
            this.productsPanel.Name = "productsPanel";
            this.productsPanel.Padding = new System.Windows.Forms.Padding(8);
            this.productsPanel.Size = new System.Drawing.Size(1040, 480);
            this.productsPanel.TabIndex = 1;
            this.productsPanel.WrapContents = false;
            this.productsPanel.SizeChanged += new System.EventHandler(this.OnProductsPanelSizeChanged);
            //
            // filterPanel
            //
            this.filterPanel.Controls.Add(this.searchLabel);
            this.filterPanel.Controls.Add(this.searchTextBox);
            this.filterPanel.Controls.Add(this.categoryLabel);
            this.filterPanel.Controls.Add(this.categoryComboBox);
            this.filterPanel.Controls.Add(this.sortLabel);
            this.filterPanel.Controls.Add(this.sortComboBox);
            this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterPanel.Location = new System.Drawing.Point(0, 80);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Size = new System.Drawing.Size(1040, 60);
            this.filterPanel.TabIndex = 2;
            //
            // searchLabel
            //
            this.searchLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.searchLabel.Location = new System.Drawing.Point(12, 18);
            this.searchLabel.Name = "searchLabel";
            this.searchLabel.Size = new System.Drawing.Size(54, 24);
            this.searchLabel.TabIndex = 3;
            this.searchLabel.Text = "Поиск:";
            this.searchLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // searchTextBox
            //
            this.searchTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.searchTextBox.Location = new System.Drawing.Point(70, 16);
            this.searchTextBox.MaxLength = 100;
            this.searchTextBox.Name = "searchTextBox";
            this.searchTextBox.Size = new System.Drawing.Size(270, 27);
            this.searchTextBox.TabIndex = 4;
            this.searchTextBox.TextChanged += new System.EventHandler(this.OnFilterChanged);
            //
            // categoryLabel
            //
            this.categoryLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.categoryLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.categoryLabel.Location = new System.Drawing.Point(356, 18);
            this.categoryLabel.Name = "categoryLabel";
            this.categoryLabel.Size = new System.Drawing.Size(84, 24);
            this.categoryLabel.TabIndex = 5;
            this.categoryLabel.Text = "Категория:";
            this.categoryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // categoryComboBox
            //
            this.categoryComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.categoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.categoryComboBox.Location = new System.Drawing.Point(444, 16);
            this.categoryComboBox.Name = "categoryComboBox";
            this.categoryComboBox.Size = new System.Drawing.Size(200, 27);
            this.categoryComboBox.TabIndex = 6;
            this.categoryComboBox.SelectedIndexChanged += new System.EventHandler(this.OnFilterChanged);
            //
            // sortLabel
            //
            this.sortLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sortLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.sortLabel.Location = new System.Drawing.Point(662, 18);
            this.sortLabel.Name = "sortLabel";
            this.sortLabel.Size = new System.Drawing.Size(106, 24);
            this.sortLabel.TabIndex = 7;
            this.sortLabel.Text = "Сортировка:";
            this.sortLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // sortComboBox
            //
            this.sortComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sortComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sortComboBox.Location = new System.Drawing.Point(772, 16);
            this.sortComboBox.Name = "sortComboBox";
            this.sortComboBox.Size = new System.Drawing.Size(256, 27);
            this.sortComboBox.TabIndex = 8;
            this.sortComboBox.Items.AddRange(new object[] {
                "Без сортировки",
                "Цена: по возрастанию",
                "Цена: по убыванию"});
            this.sortComboBox.SelectedIndexChanged += new System.EventHandler(this.OnFilterChanged);
            //
            // headerControl
            //
            this.headerControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerControl.Location = new System.Drawing.Point(0, 0);
            this.headerControl.Name = "headerControl";
            this.headerControl.Size = new System.Drawing.Size(1040, 80);
            this.headerControl.TabIndex = 9;
            this.headerControl.Title = "Каталог товаров";
            //
            // footerPanel
            //
            this.footerPanel.Controls.Add(this.backButton);
            this.footerPanel.Controls.Add(this.countLabel);
            this.footerPanel.Controls.Add(this.ordersButton);
            this.footerPanel.Controls.Add(this.cartButton);
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(246)))), ((int)(((byte)(231)))));
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 620);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(1040, 60);
            this.footerPanel.TabIndex = 10;
            //
            // backButton
            //
            this.backButton.Location = new System.Drawing.Point(12, 10);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 11;
            this.backButton.Text = "Назад";
            this.backButton.Click += new System.EventHandler(this.OnBackButtonClick);
            //
            // countLabel
            //
            this.countLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.countLabel.Location = new System.Drawing.Point(148, 18);
            this.countLabel.Name = "countLabel";
            this.countLabel.Size = new System.Drawing.Size(320, 24);
            this.countLabel.TabIndex = 12;
            this.countLabel.Text = "";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ordersButton
            //
            this.ordersButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ordersButton.Location = new System.Drawing.Point(628, 10);
            this.ordersButton.Name = "ordersButton";
            this.ordersButton.Size = new System.Drawing.Size(180, 40);
            this.ordersButton.TabIndex = 13;
            this.ordersButton.Text = "Список заказов";
            this.ordersButton.Click += new System.EventHandler(this.OnOrdersButtonClick);
            //
            // cartButton
            //
            this.cartButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cartButton.Location = new System.Drawing.Point(820, 10);
            this.cartButton.Name = "cartButton";
            this.cartButton.Size = new System.Drawing.Size(208, 40);
            this.cartButton.TabIndex = 14;
            this.cartButton.Text = "Текущий заказ";
            this.cartButton.Click += new System.EventHandler(this.OnCartButtonClick);
            //
            // CatalogForm
            //
            this.ClientSize = new System.Drawing.Size(1040, 680);
            this.MinimumSize = new System.Drawing.Size(960, 640);
            this.Controls.Add(this.emptyLabel);
            this.Controls.Add(this.productsPanel);
            this.Controls.Add(this.filterPanel);
            this.Controls.Add(this.headerControl);
            this.Controls.Add(this.footerPanel);
            this.Name = "CatalogForm";
            this.Text = "Чудо Обувь — Каталог товаров";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OnCatalogFormClosing);
            this.Load += new System.EventHandler(this.OnFormLoad);
            this.filterPanel.ResumeLayout(false);
            this.filterPanel.PerformLayout();
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label emptyLabel;
        private System.Windows.Forms.FlowLayoutPanel productsPanel;
        private System.Windows.Forms.Panel filterPanel;
        private System.Windows.Forms.Label searchLabel;
        private System.Windows.Forms.TextBox searchTextBox;
        private System.Windows.Forms.Label categoryLabel;
        private System.Windows.Forms.ComboBox categoryComboBox;
        private System.Windows.Forms.Label sortLabel;
        private System.Windows.Forms.ComboBox sortComboBox;
        private ChudoObuv.Controls.HeaderControl headerControl;
        private System.Windows.Forms.Panel footerPanel;
        private ChudoObuv.Controls.SecondaryButton backButton;
        private System.Windows.Forms.Label countLabel;
        private ChudoObuv.Controls.SecondaryButton ordersButton;
        private ChudoObuv.Controls.AccentButton cartButton;
    }
}
