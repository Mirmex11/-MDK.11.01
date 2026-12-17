using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Forms
{
    public partial class OrderForm : BaseForm
    {
        private readonly OrderRepository orderRepository = new OrderRepository();
        private readonly UserRepository userRepository = new UserRepository();
        private readonly User currentUser;
        private readonly Cart cart;
        private bool isQuantityUpdating;

        public OrderForm(User currentUser, Cart cart)
        {
            this.currentUser = currentUser;
            this.cart = cart;
            InitializeComponent();
            headerControl.ShowUser(currentUser);
            AppStyle.ApplyGridStyle(itemsGrid);
        }

        private CartItem SelectedItem
        {
            get { return itemsGrid.CurrentRow == null ? null : itemsGrid.CurrentRow.DataBoundItem as CartItem; }
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            orderDateValueLabel.Text = DateTime.Today.ToString("dd.MM.yyyy");
            TryExecute(LoadCustomers);
            ShowItems();
        }

        private void LoadCustomers()
        {
            // Покупатель оформляет заказ только на себя, сотрудник выбирает клиента.
            List<User> customers = currentUser.CanManageOrders
                ? userRepository.GetCustomers()
                : new List<User> { currentUser };
            customerComboBox.DisplayMember = "FullName";
            customerComboBox.ValueMember = "Id";
            customerComboBox.DataSource = customers;
            customerComboBox.Enabled = currentUser.CanManageOrders;
            customerComboBox.SelectedIndex = currentUser.CanManageOrders ? -1 : 0;
        }

        private void ShowItems()
        {
            itemsGrid.DataSource = cart.Items.ToList();
            totalLabel.Text = "Итого: " + AppStyle.FormatMoney(cart.TotalAmount);
            ShowSelectedQuantity();
        }

        private void ShowSelectedQuantity()
        {
            CartItem item = SelectedItem;
            isQuantityUpdating = true;
            quantityNumericUpDown.Enabled = item != null;
            removeButton.Enabled = item != null;

            if (item != null)
            {
                quantityNumericUpDown.Maximum = Math.Max(item.AvailableQuantity, item.Quantity);
                quantityNumericUpDown.Value = item.Quantity;
                availabilityLabel.Text = string.Format("доступно пар: {0}", item.AvailableQuantity);
            }

            isQuantityUpdating = false;
        }

        private void OnItemsGridSelectionChanged(object sender, EventArgs e)
        {
            ShowSelectedQuantity();
        }

        private void OnQuantityValueChanged(object sender, EventArgs e)
        {
            CartItem item = SelectedItem;

            if (isQuantityUpdating || item == null)
            {
                return;
            }

            item.Quantity = (int)quantityNumericUpDown.Value;
            itemsGrid.InvalidateRow(itemsGrid.CurrentRow.Index);
            totalLabel.Text = "Итого: " + AppStyle.FormatMoney(cart.TotalAmount);
        }

        private void OnRemoveButtonClick(object sender, EventArgs e)
        {
            CartItem item = SelectedItem;

            if (item == null || !UserMessage.Confirm(string.Format(
                "Удалить из заказа «{0}», размер {1}?", item.ProductName, item.SizeText)))
            {
                return;
            }

            cart.Remove(item);

            if (cart.IsEmpty)
            {
                UserMessage.ShowInformation("В заказе не осталось позиций. Выберите товары в каталоге.");
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            ShowItems();
        }

        private void OnConfirmButtonClick(object sender, EventArgs e)
        {
            User customer = customerComboBox.SelectedItem as User;

            if (customer == null)
            {
                customerErrorProvider.SetError(customerComboBox, "Выберите клиента.");
                UserMessage.ShowWarning("Клиент не выбран.\n\nВыберите клиента в списке и снова нажмите «Подтвердить заказ».");
                customerComboBox.Focus();
                return;
            }

            int orderId = 0;

            if (!TryExecute(() => orderId = orderRepository.CreateOrder(customer.Id, DateTime.Today, cart.Items)))
            {
                return;
            }

            UserMessage.ShowInformation(string.Format(
                "Заказ № {0} оформлен.\n\nКлиент: {1}\nСумма: {2}",
                orderId,
                customer.FullName,
                AppStyle.FormatMoney(cart.TotalAmount)));
            cart.Clear();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void OnCustomerSelectedIndexChanged(object sender, EventArgs e)
        {
            customerErrorProvider.SetError(customerComboBox, string.Empty);
        }

        private void OnRejectButtonClick(object sender, EventArgs e)
        {
            if (!UserMessage.Confirm("Отказаться от заказа? Все выбранные позиции будут удалены без возможности восстановления."))
            {
                return;
            }

            cart.Clear();
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void OnBackButtonClick(object sender, EventArgs e)
        {
            Close();
        }
    }
}
