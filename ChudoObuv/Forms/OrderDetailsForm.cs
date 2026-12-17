using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Forms
{
    public partial class OrderDetailsForm : BaseForm
    {
        private readonly OrderRepository orderRepository = new OrderRepository();
        private readonly User currentUser;
        private readonly OrderSummary order;

        // Удалённые позиции исчезают из базы данных только после нажатия «Сохранить».
        private readonly List<int> removedItemIds = new List<int>();

        private List<OrderItem> items = new List<OrderItem>();

        public OrderDetailsForm(User currentUser, OrderSummary order)
        {
            this.currentUser = currentUser;
            this.order = order;
            InitializeComponent();
            headerControl.ShowUser(currentUser);
            AppStyle.ApplyGridStyle(itemsGrid);
            ConfigureAccess();
        }

        private bool HasChanges
        {
            get
            {
                return currentUser.CanEditOrders &&
                    (removedItemIds.Count > 0 || orderDatePicker.Value.Date != order.OrderDate.Date);
            }
        }

        private void ConfigureAccess()
        {
            string title = string.Format(
                currentUser.CanEditOrders ? "Редактирование заказа № {0}" : "Состав заказа № {0}",
                order.Id);
            Text = "Чудо Обувь — " + title;
            headerControl.Title = title;
            orderDatePicker.Enabled = currentUser.CanEditOrders;
            removeButton.Visible = currentUser.CanEditOrders;
            saveButton.Visible = currentUser.CanEditOrders;
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            // Дата заказа не может быть в будущем. Уже сохранённая более поздняя дата остаётся допустимой.
            orderDatePicker.MaxDate = order.OrderDate > DateTime.Today ? order.OrderDate : DateTime.Today;
            orderDatePicker.Value = order.OrderDate;
            customerValueLabel.Text = order.CustomerFullName;
            TryExecute(() => items = orderRepository.GetOrderItems(order.Id));
            ShowItems();
        }

        private void ShowItems()
        {
            itemsGrid.DataSource = items.ToList();
            totalLabel.Text = "Итого: " + AppStyle.FormatMoney(items.Sum(item => item.Amount));
            removeButton.Enabled = items.Count > 0;
            saveButton.Enabled = items.Count > 0;
        }

        private void OnRemoveButtonClick(object sender, EventArgs e)
        {
            OrderItem item = itemsGrid.CurrentRow == null ? null : itemsGrid.CurrentRow.DataBoundItem as OrderItem;

            if (item == null)
            {
                UserMessage.ShowWarning("Позиция не выбрана.\n\nВыделите строку в составе заказа и повторите действие.");
                return;
            }

            if (items.Count == 1)
            {
                UserMessage.ShowWarning(
                    "Это последняя позиция, а пустой заказ хранить нельзя.\n\n" +
                    "Чтобы убрать заказ полностью, вернитесь к списку и нажмите «Удалить заказ».");
                return;
            }

            if (!UserMessage.Confirm(string.Format(
                "Удалить позицию «{0}», размер {1}?\n\nИзменение вступит в силу после нажатия «Сохранить».",
                item.ProductName,
                item.SizeText)))
            {
                return;
            }

            removedItemIds.Add(item.Id);
            items.Remove(item);
            ShowItems();
        }

        private void OnSaveButtonClick(object sender, EventArgs e)
        {
            if (!HasChanges)
            {
                UserMessage.ShowInformation("Изменений нет, сохранять нечего.");
                return;
            }

            if (!TryExecute(() => orderRepository.UpdateOrder(order.Id, orderDatePicker.Value, removedItemIds)))
            {
                return;
            }

            order.OrderDate = orderDatePicker.Value.Date;
            removedItemIds.Clear();
            UserMessage.ShowInformation("Изменения в заказе № " + order.Id + " сохранены.");
            DialogResult = DialogResult.OK;
            Close();
        }

        private void OnOrderDetailsFormClosing(object sender, FormClosingEventArgs e)
        {
            if (HasChanges && !UserMessage.Confirm("Изменения в заказе не сохранены и будут потеряны.\n\nВернуться без сохранения?"))
            {
                e.Cancel = true;
            }
        }

        private void OnBackButtonClick(object sender, EventArgs e)
        {
            Close();
        }
    }
}
