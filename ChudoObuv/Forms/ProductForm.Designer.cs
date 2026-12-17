namespace ChudoObuv.Forms
{
    partial class ProductForm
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
            this.productPictureBox = new System.Windows.Forms.PictureBox();
            this.nameLabel = new System.Windows.Forms.Label();
            this.manufacturerLabel = new System.Windows.Forms.Label();
            this.manufacturerValueLabel = new System.Windows.Forms.Label();
            this.categoryLabel = new System.Windows.Forms.Label();
            this.categoryValueLabel = new System.Windows.Forms.Label();
            this.compositionLabel = new System.Windows.Forms.Label();
            this.compositionValueLabel = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.descriptionValueLabel = new System.Windows.Forms.Label();
            this.sizeRangeLabel = new System.Windows.Forms.Label();
            this.sizeRangeValueLabel = new System.Windows.Forms.Label();
            this.priceCaptionLabel = new System.Windows.Forms.Label();
            this.priceLabel = new System.Windows.Forms.Label();
            this.oldPriceLabel = new System.Windows.Forms.Label();
            this.orderPanel = new System.Windows.Forms.Panel();
            this.sizeLabel = new System.Windows.Forms.Label();
            this.sizeComboBox = new System.Windows.Forms.ComboBox();
            this.quantityLabel = new System.Windows.Forms.Label();
            this.quantityNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.availabilityLabel = new System.Windows.Forms.Label();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.backButton = new ChudoObuv.Controls.SecondaryButton();
            this.addButton = new ChudoObuv.Controls.AccentButton();
            this.sizeErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.productPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quantityNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sizeErrorProvider)).BeginInit();
            this.orderPanel.SuspendLayout();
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
            this.headerControl.Title = "Карточка товара";
            //
            // productPictureBox
            //
            this.productPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.productPictureBox.Location = new System.Drawing.Point(16, 96);
            this.productPictureBox.Name = "productPictureBox";
            this.productPictureBox.Size = new System.Drawing.Size(376, 376);
            this.productPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.productPictureBox.TabIndex = 1;
            this.productPictureBox.TabStop = false;
            //
            // nameLabel
            //
            this.nameLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.nameLabel.AutoEllipsis = true;
            this.nameLabel.Font = new System.Drawing.Font("Calibri", 17F, System.Drawing.FontStyle.Bold);
            this.nameLabel.Location = new System.Drawing.Point(406, 92);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(620, 66);
            this.nameLabel.TabIndex = 2;
            this.nameLabel.Text = "";
            this.nameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // manufacturerLabel
            //
            this.manufacturerLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.manufacturerLabel.Location = new System.Drawing.Point(410, 166);
            this.manufacturerLabel.Name = "manufacturerLabel";
            this.manufacturerLabel.Size = new System.Drawing.Size(160, 24);
            this.manufacturerLabel.TabIndex = 3;
            this.manufacturerLabel.Text = "Производство:";
            //
            // manufacturerValueLabel
            //
            this.manufacturerValueLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.manufacturerValueLabel.AutoEllipsis = true;
            this.manufacturerValueLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.manufacturerValueLabel.Location = new System.Drawing.Point(576, 166);
            this.manufacturerValueLabel.Name = "manufacturerValueLabel";
            this.manufacturerValueLabel.Size = new System.Drawing.Size(450, 24);
            this.manufacturerValueLabel.TabIndex = 4;
            this.manufacturerValueLabel.Text = "";
            //
            // categoryLabel
            //
            this.categoryLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.categoryLabel.Location = new System.Drawing.Point(410, 194);
            this.categoryLabel.Name = "categoryLabel";
            this.categoryLabel.Size = new System.Drawing.Size(160, 24);
            this.categoryLabel.TabIndex = 5;
            this.categoryLabel.Text = "Категория:";
            //
            // categoryValueLabel
            //
            this.categoryValueLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.categoryValueLabel.AutoEllipsis = true;
            this.categoryValueLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.categoryValueLabel.Location = new System.Drawing.Point(576, 194);
            this.categoryValueLabel.Name = "categoryValueLabel";
            this.categoryValueLabel.Size = new System.Drawing.Size(450, 24);
            this.categoryValueLabel.TabIndex = 6;
            this.categoryValueLabel.Text = "";
            //
            // compositionLabel
            //
            this.compositionLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.compositionLabel.Location = new System.Drawing.Point(410, 222);
            this.compositionLabel.Name = "compositionLabel";
            this.compositionLabel.Size = new System.Drawing.Size(160, 24);
            this.compositionLabel.TabIndex = 7;
            this.compositionLabel.Text = "Состав:";
            //
            // compositionValueLabel
            //
            this.compositionValueLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.compositionValueLabel.AutoEllipsis = true;
            this.compositionValueLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.compositionValueLabel.Location = new System.Drawing.Point(576, 222);
            this.compositionValueLabel.Name = "compositionValueLabel";
            this.compositionValueLabel.Size = new System.Drawing.Size(450, 82);
            this.compositionValueLabel.TabIndex = 8;
            this.compositionValueLabel.Text = "";
            //
            // descriptionLabel
            //
            this.descriptionLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.descriptionLabel.Location = new System.Drawing.Point(410, 308);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(160, 24);
            this.descriptionLabel.TabIndex = 9;
            this.descriptionLabel.Text = "Описание:";
            //
            // descriptionValueLabel
            //
            this.descriptionValueLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.descriptionValueLabel.AutoEllipsis = true;
            this.descriptionValueLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.descriptionValueLabel.Location = new System.Drawing.Point(576, 308);
            this.descriptionValueLabel.Name = "descriptionValueLabel";
            this.descriptionValueLabel.Size = new System.Drawing.Size(450, 84);
            this.descriptionValueLabel.TabIndex = 10;
            this.descriptionValueLabel.Text = "";
            //
            // sizeRangeLabel
            //
            this.sizeRangeLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.sizeRangeLabel.Location = new System.Drawing.Point(410, 396);
            this.sizeRangeLabel.Name = "sizeRangeLabel";
            this.sizeRangeLabel.Size = new System.Drawing.Size(160, 24);
            this.sizeRangeLabel.TabIndex = 11;
            this.sizeRangeLabel.Text = "Размерный ряд:";
            //
            // sizeRangeValueLabel
            //
            this.sizeRangeValueLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.sizeRangeValueLabel.AutoEllipsis = true;
            this.sizeRangeValueLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.sizeRangeValueLabel.Location = new System.Drawing.Point(576, 396);
            this.sizeRangeValueLabel.Name = "sizeRangeValueLabel";
            this.sizeRangeValueLabel.Size = new System.Drawing.Size(450, 24);
            this.sizeRangeValueLabel.TabIndex = 12;
            this.sizeRangeValueLabel.Text = "";
            //
            // priceCaptionLabel
            //
            this.priceCaptionLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.priceCaptionLabel.Location = new System.Drawing.Point(410, 432);
            this.priceCaptionLabel.Name = "priceCaptionLabel";
            this.priceCaptionLabel.Size = new System.Drawing.Size(160, 30);
            this.priceCaptionLabel.TabIndex = 13;
            this.priceCaptionLabel.Text = "Цена со скидкой:";
            this.priceCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // priceLabel
            //
            this.priceLabel.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold);
            this.priceLabel.Location = new System.Drawing.Point(576, 428);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Size = new System.Drawing.Size(180, 36);
            this.priceLabel.TabIndex = 14;
            this.priceLabel.Text = "";
            this.priceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // oldPriceLabel
            //
            this.oldPriceLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.oldPriceLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.oldPriceLabel.Location = new System.Drawing.Point(760, 434);
            this.oldPriceLabel.Name = "oldPriceLabel";
            this.oldPriceLabel.Size = new System.Drawing.Size(266, 24);
            this.oldPriceLabel.TabIndex = 15;
            this.oldPriceLabel.Text = "";
            this.oldPriceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // orderPanel
            //
            this.orderPanel.Controls.Add(this.sizeLabel);
            this.orderPanel.Controls.Add(this.sizeComboBox);
            this.orderPanel.Controls.Add(this.quantityLabel);
            this.orderPanel.Controls.Add(this.quantityNumericUpDown);
            this.orderPanel.Controls.Add(this.availabilityLabel);
            this.orderPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.orderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(246)))), ((int)(((byte)(231)))));
            this.orderPanel.Location = new System.Drawing.Point(406, 482);
            this.orderPanel.Name = "orderPanel";
            this.orderPanel.Size = new System.Drawing.Size(622, 104);
            this.orderPanel.TabIndex = 16;
            //
            // sizeLabel
            //
            this.sizeLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.sizeLabel.Location = new System.Drawing.Point(12, 12);
            this.sizeLabel.Name = "sizeLabel";
            this.sizeLabel.Size = new System.Drawing.Size(160, 24);
            this.sizeLabel.TabIndex = 17;
            this.sizeLabel.Text = "Доступные размеры:";
            //
            // sizeComboBox
            //
            this.sizeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sizeComboBox.Location = new System.Drawing.Point(176, 10);
            this.sizeComboBox.Name = "sizeComboBox";
            this.sizeComboBox.Size = new System.Drawing.Size(120, 27);
            this.sizeComboBox.TabIndex = 18;
            this.sizeComboBox.SelectedIndexChanged += new System.EventHandler(this.OnSizeComboBoxSelectedIndexChanged);
            //
            // quantityLabel
            //
            this.quantityLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.quantityLabel.Location = new System.Drawing.Point(12, 58);
            this.quantityLabel.Name = "quantityLabel";
            this.quantityLabel.Size = new System.Drawing.Size(160, 24);
            this.quantityLabel.TabIndex = 19;
            this.quantityLabel.Text = "Количество пар:";
            //
            // quantityNumericUpDown
            //
            this.quantityNumericUpDown.Location = new System.Drawing.Point(176, 56);
            this.quantityNumericUpDown.Maximum = new decimal(new int[] {999, 0, 0, 0});
            this.quantityNumericUpDown.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.quantityNumericUpDown.Name = "quantityNumericUpDown";
            this.quantityNumericUpDown.Size = new System.Drawing.Size(120, 27);
            this.quantityNumericUpDown.TabIndex = 20;
            this.quantityNumericUpDown.Value = new decimal(new int[] {1, 0, 0, 0});
            //
            // availabilityLabel
            //
            this.availabilityLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.availabilityLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.availabilityLabel.Location = new System.Drawing.Point(324, 12);
            this.availabilityLabel.Name = "availabilityLabel";
            this.availabilityLabel.Size = new System.Drawing.Size(290, 74);
            this.availabilityLabel.TabIndex = 21;
            this.availabilityLabel.Text = "";
            //
            // footerPanel
            //
            this.footerPanel.Controls.Add(this.backButton);
            this.footerPanel.Controls.Add(this.addButton);
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(246)))), ((int)(((byte)(231)))));
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 620);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(1040, 60);
            this.footerPanel.TabIndex = 22;
            //
            // backButton
            //
            this.backButton.Location = new System.Drawing.Point(12, 10);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 23;
            this.backButton.Text = "Назад";
            this.backButton.Click += new System.EventHandler(this.OnBackButtonClick);
            //
            // addButton
            //
            this.addButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.addButton.Location = new System.Drawing.Point(820, 10);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(208, 40);
            this.addButton.TabIndex = 24;
            this.addButton.Text = "Добавить в заказ";
            this.addButton.Click += new System.EventHandler(this.OnAddButtonClick);
            //
            // sizeErrorProvider
            //
            this.sizeErrorProvider.ContainerControl = this;
            //
            // ProductForm
            //
            this.ClientSize = new System.Drawing.Size(1040, 680);
            this.MinimumSize = new System.Drawing.Size(960, 640);
            this.Controls.Add(this.headerControl);
            this.Controls.Add(this.productPictureBox);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.manufacturerLabel);
            this.Controls.Add(this.manufacturerValueLabel);
            this.Controls.Add(this.categoryLabel);
            this.Controls.Add(this.categoryValueLabel);
            this.Controls.Add(this.compositionLabel);
            this.Controls.Add(this.compositionValueLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.descriptionValueLabel);
            this.Controls.Add(this.sizeRangeLabel);
            this.Controls.Add(this.sizeRangeValueLabel);
            this.Controls.Add(this.priceCaptionLabel);
            this.Controls.Add(this.priceLabel);
            this.Controls.Add(this.oldPriceLabel);
            this.Controls.Add(this.orderPanel);
            this.Controls.Add(this.footerPanel);
            this.Name = "ProductForm";
            this.Text = "Чудо Обувь — Карточка товара";
            this.Load += new System.EventHandler(this.OnFormLoad);
            ((System.ComponentModel.ISupportInitialize)(this.productPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quantityNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sizeErrorProvider)).EndInit();
            this.orderPanel.ResumeLayout(false);
            this.orderPanel.PerformLayout();
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private ChudoObuv.Controls.HeaderControl headerControl;
        private System.Windows.Forms.PictureBox productPictureBox;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label manufacturerLabel;
        private System.Windows.Forms.Label manufacturerValueLabel;
        private System.Windows.Forms.Label categoryLabel;
        private System.Windows.Forms.Label categoryValueLabel;
        private System.Windows.Forms.Label compositionLabel;
        private System.Windows.Forms.Label compositionValueLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label descriptionValueLabel;
        private System.Windows.Forms.Label sizeRangeLabel;
        private System.Windows.Forms.Label sizeRangeValueLabel;
        private System.Windows.Forms.Label priceCaptionLabel;
        private System.Windows.Forms.Label priceLabel;
        private System.Windows.Forms.Label oldPriceLabel;
        private System.Windows.Forms.Panel orderPanel;
        private System.Windows.Forms.Label sizeLabel;
        private System.Windows.Forms.ComboBox sizeComboBox;
        private System.Windows.Forms.Label quantityLabel;
        private System.Windows.Forms.NumericUpDown quantityNumericUpDown;
        private System.Windows.Forms.Label availabilityLabel;
        private System.Windows.Forms.Panel footerPanel;
        private ChudoObuv.Controls.SecondaryButton backButton;
        private ChudoObuv.Controls.AccentButton addButton;
        private System.Windows.Forms.ErrorProvider sizeErrorProvider;
    }
}
