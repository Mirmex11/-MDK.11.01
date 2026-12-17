using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Forms
{
    public partial class ProductForm : BaseForm
    {
        private readonly ProductRepository productRepository = new ProductRepository();
        private readonly Product product;
        private readonly Cart cart;

        public ProductForm(User currentUser, Product product, Cart cart)
        {
            this.product = product;
            this.cart = cart;
            InitializeComponent();
            headerControl.ShowUser(currentUser);
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            productPictureBox.Image = ProductImageProvider.GetImage(product.ImageFileName);
            nameLabel.Text = product.Name;
            manufacturerValueLabel.Text = product.ManufacturerName;
            categoryValueLabel.Text = product.CategoryName + " / " + product.SubcategoryName;
            compositionValueLabel.Text = product.Composition;
            descriptionValueLabel.Text = product.Description;
            priceLabel.Text = AppStyle.FormatMoney(product.DiscountedPrice);
            oldPriceLabel.Text = "без скидки " + AppStyle.FormatMoney(product.Price);
            oldPriceLabel.Visible = product.HasDiscount;

            if (!TryExecute(LoadSizes))
            {
                addButton.Enabled = false;
            }
        }

        private void LoadSizes()
        {
            List<StockItem> stockItems = productRepository.GetStockItems(product.Id);
            List<StockItem> availableItems = stockItems.Where(item => item.Quantity > 0).ToList();
            sizeRangeValueLabel.Text = stockItems.Count == 0
                ? "не указан"
                : string.Join("; ", stockItems.Select(item => item.SizeText));
            sizeComboBox.DisplayMember = "SizeText";
            sizeComboBox.ValueMember = "Id";
            sizeComboBox.DataSource = availableItems;
            sizeComboBox.SelectedIndex = -1;

            if (availableItems.Count == 0)
            {
                availabilityLabel.Text = "Нет в наличии: все размеры этой модели заказаны.";
                sizeComboBox.Enabled = false;
                quantityNumericUpDown.Enabled = false;
                addButton.Enabled = false;
            }
        }

        private void OnSizeComboBoxSelectedIndexChanged(object sender, EventArgs e)
        {
            StockItem stockItem = sizeComboBox.SelectedItem as StockItem;

            if (stockItem == null)
            {
                availabilityLabel.Text = "Выберите размер, чтобы увидеть остаток.";
                return;
            }

            int quantityInCart = cart.GetQuantity(stockItem.Id);
            sizeErrorProvider.SetError(sizeComboBox, string.Empty);
            availabilityLabel.Text = quantityInCart == 0
                ? string.Format("Доступно пар: {0}", stockItem.Quantity)
                : string.Format("Доступно пар: {0}, в текущем заказе: {1}", stockItem.Quantity, quantityInCart);
        }

        private void OnAddButtonClick(object sender, EventArgs e)
        {
            StockItem stockItem = sizeComboBox.SelectedItem as StockItem;

            if (stockItem == null)
            {
                sizeErrorProvider.SetError(sizeComboBox, "Выберите размер.");
                UserMessage.ShowWarning("Размер не выбран.\n\nВыберите размер в списке «Доступные размеры» и повторите действие.");
                sizeComboBox.Focus();
                return;
            }

            int quantity;

            // Читается текст поля: так в расчёт всегда попадает именно то число, которое видит пользователь.
            if (!int.TryParse(quantityNumericUpDown.Text, out quantity) || quantity <= 0)
            {
                UserMessage.ShowWarning("Количество указано неверно.\n\nВведите целое число пар, не меньше одной.");
                quantityNumericUpDown.Focus();
                return;
            }

            if (TryExecute(() => cart.Add(product, stockItem, quantity)))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void OnBackButtonClick(object sender, EventArgs e)
        {
            Close();
        }
    }
}
