using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ChudoObuv.Controls;
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Forms
{
    public partial class CatalogForm : BaseForm
    {
        private const int AllCategoriesId = 0;
        private const int AscendingSortIndex = 1;
        private const int DescendingSortIndex = 2;

        private readonly ProductRepository productRepository = new ProductRepository();
        private readonly Cart cart = new Cart();
        private readonly User currentUser;

        // Каталог открыт из списка заказов: после подтверждения заказа окно закрывается.
        private readonly bool isNewOrderMode;

        private readonly List<ProductCard> productCards = new List<ProductCard>();
        private bool areFiltersReady;

        public CatalogForm(User currentUser, bool isNewOrderMode)
        {
            this.currentUser = currentUser;
            this.isNewOrderMode = isNewOrderMode;
            InitializeComponent();
            headerControl.ShowUser(currentUser);
            ConfigureAccess();
        }

        private void ConfigureAccess()
        {
            bool isAuthorized = currentUser != null;
            filterPanel.Visible = isAuthorized;
            cartButton.Visible = isAuthorized;
            ordersButton.Visible = isAuthorized && currentUser.CanManageOrders && !isNewOrderMode;

            if (isNewOrderMode)
            {
                Text = "Чудо Обувь — Новый заказ: выбор товаров";
                headerControl.Title = "Новый заказ: выбор товаров";
            }
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            UpdateCartButton();

            if (currentUser != null)
            {
                TryExecute(LoadFilters);
            }

            LoadProducts();
        }

        private void LoadFilters()
        {
            List<Category> categories = productRepository.GetCategories();
            categories.Insert(0, new Category { Id = AllCategoriesId, Name = "Все категории" });
            categoryComboBox.DisplayMember = "Name";
            categoryComboBox.ValueMember = "Id";
            categoryComboBox.DataSource = categories;
            sortComboBox.SelectedIndex = 0;
            areFiltersReady = true;
        }

        private void LoadProducts()
        {
            List<Product> products = null;

            if (!TryExecute(() => products = productRepository.GetProducts(DateTime.Today)))
            {
                emptyLabel.Text = "Каталог не загружен. Устраните ошибку подключения и откройте каталог снова.";
                emptyLabel.Visible = true;
                return;
            }

            productsPanel.SuspendLayout();
            productsPanel.Controls.Clear();
            productCards.ForEach(card => card.Dispose());
            productCards.Clear();

            foreach (Product product in products)
            {
                ProductCard card = new ProductCard();
                card.ShowProduct(product);
                card.ProductSelected += OnProductSelected;
                productCards.Add(card);
            }

            productsPanel.ResumeLayout(false);
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<ProductCard> cards = productCards;

            if (areFiltersReady)
            {
                cards = SortCards(FilterCards(cards));
            }

            ProductCard[] visibleCards = cards.ToArray();
            productsPanel.SuspendLayout();
            productsPanel.Controls.Clear();
            SetCardsWidth(visibleCards);
            productsPanel.Controls.AddRange(visibleCards);
            productsPanel.ResumeLayout(true);
            productsPanel.AutoScrollPosition = System.Drawing.Point.Empty;

            emptyLabel.Text = "По вашему запросу ничего не найдено. Измените текст поиска или выберите «Все категории».";
            emptyLabel.Visible = visibleCards.Length == 0;
            countLabel.Text = string.Format("Показано товаров: {0} из {1}", visibleCards.Length, productCards.Count);
        }

        private IEnumerable<ProductCard> FilterCards(IEnumerable<ProductCard> cards)
        {
            string searchText = searchTextBox.Text.Trim();
            Category category = categoryComboBox.SelectedItem as Category;

            if (category != null && category.Id != AllCategoriesId)
            {
                cards = cards.Where(card => card.Product.CategoryId == category.Id);
            }

            if (searchText.Length > 0)
            {
                cards = cards.Where(card =>
                    ContainsText(card.Product.Name, searchText) ||
                    ContainsText(card.Product.Description, searchText));
            }

            return cards;
        }

        private IEnumerable<ProductCard> SortCards(IEnumerable<ProductCard> cards)
        {
            switch (sortComboBox.SelectedIndex)
            {
                case AscendingSortIndex:
                    return cards.OrderBy(card => card.Product.DiscountedPrice);
                case DescendingSortIndex:
                    return cards.OrderByDescending(card => card.Product.DiscountedPrice);
                default:
                    return cards;
            }
        }

        private static bool ContainsText(string source, string searchText)
        {
            return source.IndexOf(searchText, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        // Место под полосу прокрутки резервируется всегда, иначе появляется горизонтальная прокрутка.
        private void SetCardsWidth(IEnumerable<ProductCard> cards)
        {
            int width = productsPanel.Width
                - productsPanel.Padding.Horizontal
                - SystemInformation.VerticalScrollBarWidth
                - 10;

            foreach (ProductCard card in cards)
            {
                card.Width = width;
            }
        }

        private void UpdateCartButton()
        {
            cartButton.Text = cart.IsEmpty ? "Текущий заказ" : string.Format("Текущий заказ ({0})", cart.PairCount);
        }

        private void OnProductsPanelSizeChanged(object sender, EventArgs e)
        {
            SetCardsWidth(productCards);
        }

        private void OnFilterChanged(object sender, EventArgs e)
        {
            if (areFiltersReady)
            {
                ApplyFilters();
            }
        }

        private void OnProductSelected(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                UserMessage.ShowInformation(
                    "Выбирать товары и оформлять заказы могут только авторизованные пользователи.\n\n" +
                    "Нажмите «Назад» и войдите по своему логину.");
                return;
            }

            Product product = ((ProductCard)sender).Product;
            OpenPage(new ProductForm(currentUser, product, cart));
            UpdateCartButton();
        }

        private void OnCartButtonClick(object sender, EventArgs e)
        {
            if (cart.IsEmpty)
            {
                UserMessage.ShowInformation(
                    "Текущий заказ пуст.\n\nВыберите товар в каталоге, укажите размер и количество и нажмите «Добавить в заказ».");
                return;
            }

            DialogResult result = OpenPage(new OrderForm(currentUser, cart));
            UpdateCartButton();

            if (result != DialogResult.OK)
            {
                return;
            }

            if (isNewOrderMode)
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            LoadProducts();
        }

        private void OnOrdersButtonClick(object sender, EventArgs e)
        {
            OpenPage(new OrdersForm(currentUser));
            LoadProducts();
        }

        private void OnBackButtonClick(object sender, EventArgs e)
        {
            Close();
        }

        private void OnCatalogFormClosing(object sender, FormClosingEventArgs e)
        {
            if (!cart.IsEmpty && !UserMessage.Confirm(
                "Текущий заказ не подтверждён. Если выйти из каталога, выбранные товары будут потеряны.\n\nВыйти?"))
            {
                e.Cancel = true;
            }
        }
    }
}
