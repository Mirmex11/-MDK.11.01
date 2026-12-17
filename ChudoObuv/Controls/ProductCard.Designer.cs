namespace ChudoObuv.Controls
{
    partial class ProductCard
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary>
        /// Требуемый метод для поддержки конструктора.
        /// </summary>
        private void InitializeComponent()
        {
            this.productPictureBox = new System.Windows.Forms.PictureBox();
            this.titleLabel = new System.Windows.Forms.Label();
            this.categoryLabel = new System.Windows.Forms.Label();
            this.quantityLabel = new System.Windows.Forms.Label();
            this.compositionLabel = new System.Windows.Forms.Label();
            this.priceLabel = new System.Windows.Forms.Label();
            this.oldPriceLabel = new System.Windows.Forms.Label();
            this.discountLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.productPictureBox)).BeginInit();
            this.SuspendLayout();
            //
            // productPictureBox
            //
            this.productPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.productPictureBox.Location = new System.Drawing.Point(10, 10);
            this.productPictureBox.Name = "productPictureBox";
            this.productPictureBox.Size = new System.Drawing.Size(130, 120);
            this.productPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.productPictureBox.TabIndex = 0;
            this.productPictureBox.TabStop = false;
            //
            // titleLabel
            //
            this.titleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.titleLabel.AutoEllipsis = true;
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            this.titleLabel.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(152, 8);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(620, 28);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "Производство | Наименование";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // categoryLabel
            //
            this.categoryLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.categoryLabel.AutoEllipsis = true;
            this.categoryLabel.BackColor = System.Drawing.Color.Transparent;
            this.categoryLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.categoryLabel.Location = new System.Drawing.Point(152, 40);
            this.categoryLabel.Name = "categoryLabel";
            this.categoryLabel.Size = new System.Drawing.Size(620, 22);
            this.categoryLabel.TabIndex = 2;
            this.categoryLabel.Text = "Категория";
            //
            // quantityLabel
            //
            this.quantityLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.quantityLabel.BackColor = System.Drawing.Color.Transparent;
            this.quantityLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.quantityLabel.Location = new System.Drawing.Point(152, 64);
            this.quantityLabel.Name = "quantityLabel";
            this.quantityLabel.Size = new System.Drawing.Size(620, 22);
            this.quantityLabel.TabIndex = 3;
            this.quantityLabel.Text = "Количество";
            //
            // compositionLabel
            //
            this.compositionLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.compositionLabel.AutoEllipsis = true;
            this.compositionLabel.BackColor = System.Drawing.Color.Transparent;
            this.compositionLabel.Font = new System.Drawing.Font("Calibri", 10.5F);
            this.compositionLabel.Location = new System.Drawing.Point(152, 90);
            this.compositionLabel.Name = "compositionLabel";
            this.compositionLabel.Size = new System.Drawing.Size(620, 42);
            this.compositionLabel.TabIndex = 4;
            this.compositionLabel.Text = "Состав";
            //
            // priceLabel
            //
            this.priceLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.priceLabel.BackColor = System.Drawing.Color.Transparent;
            this.priceLabel.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold);
            this.priceLabel.Location = new System.Drawing.Point(784, 26);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Size = new System.Drawing.Size(196, 36);
            this.priceLabel.TabIndex = 5;
            this.priceLabel.Text = "Цена";
            this.priceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // oldPriceLabel
            //
            this.oldPriceLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.oldPriceLabel.BackColor = System.Drawing.Color.Transparent;
            this.oldPriceLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Strikeout);
            this.oldPriceLabel.Location = new System.Drawing.Point(784, 64);
            this.oldPriceLabel.Name = "oldPriceLabel";
            this.oldPriceLabel.Size = new System.Drawing.Size(196, 24);
            this.oldPriceLabel.TabIndex = 6;
            this.oldPriceLabel.Text = "Цена без скидки";
            this.oldPriceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // discountLabel
            //
            this.discountLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.discountLabel.BackColor = System.Drawing.Color.Transparent;
            this.discountLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.discountLabel.Location = new System.Drawing.Point(784, 90);
            this.discountLabel.Name = "discountLabel";
            this.discountLabel.Size = new System.Drawing.Size(196, 24);
            this.discountLabel.TabIndex = 7;
            this.discountLabel.Text = "скидка 25%";
            this.discountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // ProductCard
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 8);
            this.ResizeRedraw = true;
            this.Size = new System.Drawing.Size(990, 140);
            this.Controls.Add(this.productPictureBox);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.categoryLabel);
            this.Controls.Add(this.quantityLabel);
            this.Controls.Add(this.compositionLabel);
            this.Controls.Add(this.priceLabel);
            this.Controls.Add(this.oldPriceLabel);
            this.Controls.Add(this.discountLabel);
            this.Name = "ProductCard";
            ((System.ComponentModel.ISupportInitialize)(this.productPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox productPictureBox;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label categoryLabel;
        private System.Windows.Forms.Label quantityLabel;
        private System.Windows.Forms.Label compositionLabel;
        private System.Windows.Forms.Label priceLabel;
        private System.Windows.Forms.Label oldPriceLabel;
        private System.Windows.Forms.Label discountLabel;
    }
}
