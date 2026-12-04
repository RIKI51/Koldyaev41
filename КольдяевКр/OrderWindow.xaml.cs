using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
 
namespace КольдяевКр
{
    /// <summary>
    /// Позиция заказа для отображения: товар + количество в заказе.
    /// Количество в заказе хранится отдельно от остатка на складе,
    /// поэтому остаток товара (ProductQuantityInStock) больше не портится.
    /// </summary>
    public class OrderItem : INotifyPropertyChanged
    {
        public Product Product { get; }
        public OrderProduct OrderProduct { get; }

        public OrderItem(Product product, OrderProduct orderProduct)
        {
            Product = product;
            OrderProduct = orderProduct;
        }

        public int Quantity
        {
            get { return OrderProduct.Amount; }
            set
            {
                OrderProduct.Amount = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Quantity)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    public partial class OrderWindow : Window
    {
        // Списки приходят из окна со списком товаров и изменяются здесь же,
        // чтобы после закрытия окна там можно было скрыть/показать кнопку «Просмотр заказа».
        private readonly List<OrderProduct> orderProducts;
        private readonly List<Product> products;

        private readonly ObservableCollection<OrderItem> items = new ObservableCollection<OrderItem>();
        private readonly int? clientId;
        private int orderId;

        public OrderWindow(List<OrderProduct> selectedOrderProducts, List<Product> selectedProducts, string fio, int? clientId = null)
        {
            InitializeComponent();

            orderProducts = selectedOrderProducts;
            products = selectedProducts;
            this.clientId = clientId;

            PickupCombo.ItemsSource = Koldyaev41Entities2.GetContext().PickupPoint.ToList();

            
            bool isAuthorized = !string.IsNullOrWhiteSpace(fio);
            ClientLabelTB.Visibility = isAuthorized ? Visibility.Visible : Visibility.Collapsed;
            ClientTB.Visibility = ClientLabelTB.Visibility;
            ClientTB.Text = fio;

           
            orderId = GetNextOrderId();
            TBOrderID.Text = orderId.ToString();

          
            foreach (Product product in products)
            {
                var orderProduct = orderProducts.FirstOrDefault(p => p.ProductArticleNumber == product.ProductArticleNumber);
                if (orderProduct == null)
                {
                    orderProduct = new OrderProduct
                    {
                        ProductArticleNumber = product.ProductArticleNumber,
                        Amount = 1
                    };
                    orderProducts.Add(orderProduct);
                }
                items.Add(new OrderItem(product, orderProduct));
            }

            ShoeListView.ItemsSource = items;

            OrderDP.SelectedDate = DateTime.Now;
            RecalculateOrder();
        }

        private int GetNextOrderId()
        {
            var context = Koldyaev41Entities2.GetContext();
            return context.Order.Any() ? context.Order.Max(o => o.OrderID) + 1 : 1;
        }
        private int GetNextReceiveCode()
        {
            var context = Koldyaev41Entities2.GetContext();
            return (context.Order.Max(o => (int?)o.OrderReceiveCode) ?? 900) + 1;
        }

        private void SetDeliveryDate()
        {
            bool allInStock = items.All(i =>
                i.Product.ProductQuantityInStock > 3 &&
                i.Product.ProductQuantityInStock >= i.Quantity);

            DeliveryDP.SelectedDate = DateTime.Now.AddDays(allInStock ? 3 : 6);
        }

        private void CountSum()
        {
            decimal sum = 0;
            decimal discount = 0;

            foreach (OrderItem item in items)
            {
                decimal cost = Convert.ToDecimal(item.Product.ProductCost) * item.Quantity;
                sum += cost;
                discount += cost * Convert.ToDecimal(item.Product.ProductDiscountAmount) / 100;
            }

            SumTB.Text = (sum - discount).ToString("0.00") + " рублей";
            DiscountTB.Text = discount.ToString("0.00") + " рублей";
        }

        private void RecalculateOrder()
        {
            SetDeliveryDate();
            CountSum();
        }

        private void RemoveItem(OrderItem item)
        {
            items.Remove(item);
            orderProducts.Remove(item.OrderProduct);
            products.Remove(item.Product);
        }

        private void AfterChange()
        {
           
            if (items.Count == 0)
            {
                Close();
                return;
            }

            RecalculateOrder();
        }

        private void BtnPlus_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as OrderItem;
            if (item == null)
                return;

            item.Quantity++;
            AfterChange();
        }

        private void BtnMinus_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as OrderItem;
            if (item == null)
                return;

            item.Quantity--;
            
            if (item.Quantity <= 0)
                RemoveItem(item);

            AfterChange();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as OrderItem;
            if (item == null)
                return;

            RemoveItem(item);
            AfterChange();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (items.Count == 0)
            {
                MessageBox.Show("Заказ пуст");
                return;
            }

            var pickup = PickupCombo.SelectedItem as PickupPoint;
            if (pickup == null)
            {
                MessageBox.Show("Выберите пункт выдачи");
                return;
            }

            try
            {
                var context = Koldyaev41Entities2.GetContext();


                orderId = GetNextOrderId();
                TBOrderID.Text = orderId.ToString();

                var order = new Order
                {
                    OrderID = orderId,
                    OrderClientID = clientId,
                    OrderDate = OrderDP.SelectedDate ?? DateTime.Today,
                    OrderDeliveryDate = DeliveryDP.SelectedDate ?? DateTime.Today.AddDays(6),
                    OrderPickupPoint = pickup.IDPickupPoint,
                    OrderReceiveCode = GetNextReceiveCode(),
                    OrderStatus = "Новый"
                };
                context.Order.Add(order);

                foreach (OrderItem item in items)
                {
                    item.OrderProduct.OrderID = orderId;
                    context.OrderProduct.Add(item.OrderProduct);
                }

                context.SaveChanges();

                MessageBox.Show("Заказ сохранен");

                orderProducts.Clear();
                products.Clear();
                items.Clear();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
