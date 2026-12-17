using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Forms
{
    public partial class OrdersForm : BaseForm
    {
        private readonly OrderRepository orderRepository = new OrderRepository();
        private readonly User currentUser;

        public OrdersForm(User currentUser)
        {
            this.currentUser = currentUser;
            InitializeComponent();
            headerControl.ShowUser(currentUser);
            AppStyle.ApplyGridStyle(ordersGrid);
            detailsButton.Text = currentUser.CanEditOrders ? "Открыть / изменить" : "Состав заказа";
        }

        private OrderSummary SelectedOrder
        {
            get { return ordersGrid.CurrentRow == null ? null : ordersGrid.CurrentRow.DataBoundItem as OrderSummary; }
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            List<OrderSummary> orders = null;

            if (!TryExecute(() => orders = orderRepository.GetOrders()))
            {
                return;
            }

            ordersGrid.DataSource = orders;
            countLabel.Text = "Всего заказов: " + orders.Count;
            detailsButton.Enabled = orders.Count > 0;
            deleteButton.Enabled = orders.Count > 0;
        }

        private void OpenSelectedOrder()
        {
            OrderSummary order = SelectedOrder;

            if (order == null)
            {
                UserMessage.ShowWarning("Заказ не выбран.\n\nВыделите строку с заказом и повторите действие.");
                return;
            }

            OpenPage(new OrderDetailsForm(currentUser, order));
            LoadOrders();
        }

        private void OnDetailsButtonClick(object sender, EventArgs e)
        {
            OpenSelectedOrder();
        }

        private void OnOrdersGridCellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Двойной щелчок по заголовку столбца приходит с номером строки -1.
            if (e.RowIndex >= 0)
            {
                OpenSelectedOrder();
            }
        }

        private void OnAddButtonClick(object sender, EventArgs e)
        {
            OpenPage(new CatalogForm(currentUser, true));
            LoadOrders();
        }

        private void OnDeleteButtonClick(object sender, EventArgs e)
        {
            OrderSummary order = SelectedOrder;

            if (order == null)
            {
                UserMessage.ShowWarning("Заказ не выбран.\n\nВыделите строку с заказом и повторите действие.");
                return;
            }

            bool isConfirmed = UserMessage.Confirm(string.Format(
                "Удалить заказ № {0} от {1:dd.MM.yyyy}, клиент {2}?\n\n" +
                "Восстановить заказ будет нельзя. Заказанные пары снова станут доступны в каталоге.",
                order.Id,
                order.OrderDate,
                order.CustomerFullName));

            if (!isConfirmed)
            {
                return;
            }

            TryExecute(() => orderRepository.DeleteOrder(order.Id));
            LoadOrders();
        }

        private void OnBackButtonClick(object sender, EventArgs e)
        {
            Close();
        }
    }
}
