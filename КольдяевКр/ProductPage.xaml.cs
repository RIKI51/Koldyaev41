using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace КольдяевКр
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        private readonly List<OrderProduct> selectedOrderProducts = new List<OrderProduct>();
        private readonly List<Product> selectedProducts = new List<Product>();
        private readonly User currentUser;

        public ProductPage(User user)
        {
            InitializeComponent();
            currentUser = user;

            if (user != null)
            {
                FIOTB.Text = "Вы авторизованы как: " + user.UserSurname + " " + user.UserName + " " + user.UserPatronymic;

                switch (user.UserRole)
                {
                    case 1:
                        RoleTB.Text = "Роль: Клиент";
                        break;
                    case 2:
                        RoleTB.Text = "Роль: Менеджер";
                        break;
                    case 3:
                        RoleTB.Text = "Роль: Администратор";
                        break;
                }
            }
            else
            {
                FIOTB.Text = "Вы авторизованы как Гость";
                RoleTB.Text = "Гость";
            }

            var currentProduct = Koldyaev41Entities2.GetContext().Product.ToList();
            ProductListView.ItemsSource = currentProduct;

            

            ComboType.SelectedIndex = 0;

            UpdateProduct();
        }
        
        public void UpdateProduct()
        {
            var currentProduct = Koldyaev41Entities2.GetContext().Product.ToList();

            int totalCount = currentProduct.Count;

            if(ComboType.SelectedIndex == 0)
            {

            }
            if(ComboType.SelectedIndex == 1)
            {
                currentProduct = currentProduct.Where(p => (p.ProductDiscountAmount >= 0 && p.ProductDiscountAmount <= 9.99)).ToList();
            }
            if(ComboType.SelectedIndex == 2)
            {
                currentProduct = currentProduct.Where(p => (p.ProductDiscountAmount >= 10 && p.ProductDiscountAmount <= 14.99)).ToList();
            }
            if(ComboType.SelectedIndex == 3)
            {
                currentProduct = currentProduct.Where(p => (p.ProductDiscountAmount >= 15)).ToList();
            }

            currentProduct = currentProduct.Where(p => p.ProductName.ToLower().Contains(TBoxSearch.Text.ToLower())).ToList();

            if(RButtonDown.IsChecked.Value)
            {
                currentProduct = currentProduct.OrderByDescending(p => p.ProductCost).ToList();
            }
            if(RButtonUp.IsChecked.Value)
            {
                currentProduct = currentProduct.OrderBy(p => p.ProductCost).ToList();
            }

            ProductListView.ItemsSource = currentProduct;

            CountTextBlock.Text = $"кол-во {currentProduct.Count} из {totalCount}";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage());
           
        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProduct();
        }

        private void ComboType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProduct();
        }

        private void RButtonUp_Checked(object sender, RoutedEventArgs e)
        {
            UpdateProduct();
        }

        private void RButtonDown_Checked(object sender, RoutedEventArgs e)
        {
            UpdateProduct();
        }
        private void MenuAddToOrder_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductListView.SelectedItem as Product;
            if (product == null)
                return;

            var orderProduct = selectedOrderProducts.FirstOrDefault(p => p.ProductArticleNumber == product.ProductArticleNumber);
            if (orderProduct != null)
            {
                orderProduct.Amount++;
            }
            else
            {
                selectedOrderProducts.Add(new OrderProduct { ProductArticleNumber = product.ProductArticleNumber, Amount = 1 });
                selectedProducts.Add(product);
            }

            UpdateOrderButton();
        }

        private void ViewOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            string fio = currentUser == null
                ? ""
                : currentUser.UserSurname + " " + currentUser.UserName + " " + currentUser.UserPatronymic;

            new OrderWindow(selectedOrderProducts, selectedProducts, fio, currentUser?.UserID).ShowDialog();
            UpdateOrderButton();
        }

        private void UpdateOrderButton()
        {
            ViewOrderBtn.Visibility = selectedProducts.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
