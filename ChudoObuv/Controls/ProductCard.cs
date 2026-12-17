using System;
using System.Drawing;
using System.Windows.Forms;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Controls
{
    public partial class ProductCard : UserControl
    {
        private bool isHovered;

        public ProductCard()
        {
            InitializeComponent();
            SubscribeToMouseEvents(this);
        }

        public event EventHandler ProductSelected;

        public Product Product { get; private set; }

        public void ShowProduct(Product product)
        {
            Product = product;
            BackColor = product.IsLowStock ? AppStyle.LowStock : AppStyle.MainBackground;
            productPictureBox.Image = ProductImageProvider.GetImage(product.ImageFileName);
            titleLabel.Text = product.ManufacturerName + " | " + product.Name;
            categoryLabel.Text = "Категория: " + product.CategoryName + " / " + product.SubcategoryName;
            quantityLabel.Text = "Количество: " + product.QuantityDescription;
            compositionLabel.Text = "Состав: " + product.Composition;
            priceLabel.Text = AppStyle.FormatMoney(product.DiscountedPrice);
            oldPriceLabel.Text = AppStyle.FormatMoney(product.Price);
            oldPriceLabel.Visible = product.HasDiscount;
            discountLabel.Visible = product.HasDiscount;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int borderWidth = isHovered ? 3 : 1;
            Color borderColor = isHovered ? AppStyle.Accent : Color.Gray;
            ControlPaint.DrawBorder(
                e.Graphics,
                ClientRectangle,
                borderColor, borderWidth, ButtonBorderStyle.Solid,
                borderColor, borderWidth, ButtonBorderStyle.Solid,
                borderColor, borderWidth, ButtonBorderStyle.Solid,
                borderColor, borderWidth, ButtonBorderStyle.Solid);
        }

        // Надписи и картинка перекрывают карточку, поэтому нажатие на них тоже должно открывать товар.
        private void SubscribeToMouseEvents(Control control)
        {
            control.Click += OnCardClick;
            control.MouseEnter += OnCardMouseEnter;
            control.MouseLeave += OnCardMouseLeave;

            foreach (Control child in control.Controls)
            {
                SubscribeToMouseEvents(child);
            }
        }

        private void OnCardClick(object sender, EventArgs e)
        {
            ProductSelected?.Invoke(this, EventArgs.Empty);
        }

        private void OnCardMouseEnter(object sender, EventArgs e)
        {
            SetHovered(true);
        }

        private void OnCardMouseLeave(object sender, EventArgs e)
        {
            SetHovered(ClientRectangle.Contains(PointToClient(MousePosition)));
        }

        private void SetHovered(bool value)
        {
            if (isHovered != value)
            {
                isHovered = value;
                Invalidate();
            }
        }
    }
}
